using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq; // Fundamental para filtrar datos y sumar calorías (Where, Sum, GroupBy)
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;

namespace NutricionEnTusManos.Views
{
    public partial class FrmDashboard : Form
    {
        private Usuario _usuario; // Guarda la información del usuario logueado
        private FileService _fileService = new FileService(); // Servicio para leer los archivos CSV de comidas

        public FrmDashboard(Usuario usuario)
        {
            InitializeComponent();
            this._usuario = usuario; // Recibe el usuario desde el login
        }

        // Se ejecuta al abrir el Dashboard
        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            if (_usuario != null)
            {
                // --- Configuración visual del mensaje de bienvenida ---
                lblBienvenida.AutoSize = true;
                lblBienvenida.Text = $"¡Hola, {_usuario.Nombre}!";
                lblBienvenida.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblBienvenida.Location = new Point(10, 10);
                lblBienvenida.BringToFront();

                // Muestra peso y altura básica
                lblPeso.Text = $"{_usuario.Peso} kg";
                lblAltura.Text = $"{_usuario.Altura} m";

                // Calcula el Índice de Masa Corporal llamando al método del modelo Usuario
                double imc = _usuario.CalcularIMC();
                lblIMC.Text = imc.ToString("F2"); // Muestra el IMC con 2 decimales

                ActualizarEstadoVisual(imc); // Cambia el color del texto según el IMC
                MostrarInfoDetallada();      // Carga los macros y el progreso del día
            }
        }

        // Este método calcula todo lo relacionado con la dieta y el progreso
        private void MostrarInfoDetallada()
        {
            // A. METAS TEÓRICAS: Obtiene cuántas kcal y macros debería comer el usuario según su perfil
            var plan = _usuario.CalcularPlanPersonalizado();
            double imc = _usuario.CalcularIMC();

            // B. CONSUMO DIARIO (HOY): Carga todos los registros y filtra solo los que coincidan con la fecha de hoy
            var todosLosMenus = _fileService.CargarMenusUsuario(_usuario.Cuenta);
            var consumosHoy = todosLosMenus.Where(m => m.Fecha.Date == DateTime.Today).ToList();

            // Suma los nutrientes de todo lo que se comió hoy
            double kcalConsumidas = consumosHoy.Sum(m => m.Calorias);
            double protConsumidas = consumosHoy.Sum(m => m.Proteinas);
            double carbConsumidas = consumosHoy.Sum(m => m.Carbohidratos);
            double grasConsumidas = consumosHoy.Sum(m => m.Grasas);

            // C. ACTUALIZAR INTERFAZ (MACROS): Muestra "Consumido / Meta"
            lblProteinas.Text = $"🥩 Proteínas: {protConsumidas:N1} / {plan.prot:N1}g";
            lblCarbohidratos.Text = $"🍞 Carbos: {carbConsumidas:N1} / {plan.carbs:N1}g";
            lblGrasas.Text = $"🥑 Grasas: {grasConsumidas:N1} / {plan.grasa:N1}g";

            // D. LÓGICA DE CALORÍAS CON ESTADOS: Determina si el usuario cumplió la meta, se pasó o le falta
            string estadoHoy = _usuario.ObtenerEstadoCumplimiento(kcalConsumidas);

            if (estadoHoy == "Logro alcanzado") // Meta cumplida (color verde)
            {
                lblKcalObjetivo.Text = $"✅ {estadoHoy} ({kcalConsumidas:N0} kcal)";
                lblKcalObjetivo.ForeColor = Color.Green;
            }
            else if (estadoHoy == "Te excediste hoy") // Se pasó de calorías (color rojo)
            {
                double exceso = kcalConsumidas - plan.kcalFinales;
                lblKcalObjetivo.Text = $"⚠️ {estadoHoy} (+{exceso:N0} kcal)";
                lblKcalObjetivo.ForeColor = Color.Red;
            }
            else // Todavía puede comer más (color negro)
            {
                double faltante = plan.kcalFinales - kcalConsumidas;
                lblKcalObjetivo.Text = $"Faltan {faltante:N0} kcal para la meta";
                lblKcalObjetivo.ForeColor = Color.Black;
            }

            // Muestra el texto de salud (ej: "Peso normal", "Sobrepeso")
            lblEstadoFisico.Text = $"Estado actual: {imc:F2} ({_usuario.ObtenerEstadoSalud()})";

            // --- E. REPORTE MENSUAL: Cuenta cuántos días del mes actual el usuario logró su meta ---
            int diasCumplidos = todosLosMenus
                .Where(m => m.Fecha.Month == DateTime.Today.Month && m.Fecha.Year == DateTime.Today.Year)
                .GroupBy(m => m.Fecha.Date) // Agrupa todas las comidas por día
                .Select(grupo => grupo.Sum(x => x.Calorias)) // Suma las kcal de cada día
                .Count(totalKcalDia => _usuario.EsMetaCumplida(totalKcalDia)); // Cuenta cuáles superaron el umbral

            lblRecomendacion.Text = $"📊 Este mes: {diasCumplidos} días con Meta Lograda.";
            lblRecomendacion.ForeColor = Color.DarkBlue;
        }

        // Cambia el color del Label de estado físico según el rango de IMC
        private void ActualizarEstadoVisual(double imc)
        {
            if (imc < 18.5) { lblEstadoFisico.Text = "Bajo peso"; lblEstadoFisico.ForeColor = Color.Orange; }
            else if (imc < 24.9) { lblEstadoFisico.Text = "Peso normal"; lblEstadoFisico.ForeColor = Color.Green; }
            else if (imc < 29.9) { lblEstadoFisico.Text = "Sobrepeso"; lblEstadoFisico.ForeColor = Color.Goldenrod; }
            else { lblEstadoFisico.Text = "Obesidad"; lblEstadoFisico.ForeColor = Color.Red; }
        }

        // Botón para ir a la ventana de registro de alimentos (FrmMenu)
        private void button1_Click(object sender, EventArgs e)
        {
            FrmMenu ventanaMenu = new FrmMenu(this._usuario); // Crea la ventana y le pasa el usuario
            ventanaMenu.ShowDialog(); // Abre la ventana de forma modal (bloquea el dashboard hasta cerrar)

            // Al cerrar la ventana de comida, refresca los datos para mostrar las nuevas calorías
            MostrarInfoDetallada();
        }

        // Eventos de clics accidentales o vacíos (se pueden borrar si no los uso)
        private void label5_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void lblBienvenida_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void lblKcalObjetivo_Click(object sender, EventArgs e) { }
    }
}