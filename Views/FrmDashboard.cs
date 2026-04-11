using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;

namespace NutricionEnTusManos.Views
{
    public partial class FrmDashboard : Form
    {
        private Usuario _usuario;
        private FileService _fileService = new FileService();

        public FrmDashboard(Usuario usuario)
        {
            InitializeComponent();
            this._usuario = usuario;
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            if (_usuario != null)
            {
                lblBienvenida.AutoSize = true;
                // UNIFICACIÓN: Se cambió .Nombre por .NombreCompleto
                lblBienvenida.Text = $"¡Hola, {_usuario.NombreCompleto}!";
                lblBienvenida.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblBienvenida.Location = new Point(10, 10);
                lblBienvenida.BringToFront();

                lblPeso.Text = $"{_usuario.Peso} kg";
                lblAltura.Text = $"{_usuario.Altura} m";

                double imc = _usuario.CalcularIMC();
                lblIMC.Text = imc.ToString("F2");

                ActualizarEstadoVisual(imc);
                MostrarInfoDetallada();
            }
        }

        private void MostrarInfoDetallada()
        {
            var plan = _usuario.CalcularPlanPersonalizado();
            double imc = _usuario.CalcularIMC();

            var todosLosMenus = _fileService.CargarMenusUsuario(_usuario.Cuenta);
            var consumosHoy = todosLosMenus.Where(m => m.Fecha.Date == DateTime.Today).ToList();

            double kcalConsumidas = consumosHoy.Sum(m => m.Calorias);
            double protConsumidas = consumosHoy.Sum(m => m.Proteinas);
            double carbConsumidas = consumosHoy.Sum(m => m.Carbohidratos);
            double grasConsumidas = consumosHoy.Sum(m => m.Grasas);

            lblProteinas.Text = $"🥩 Proteínas: {protConsumidas:N1} / {plan.prot:N1}g";
            lblCarbohidratos.Text = $"🍞 Carbos: {carbConsumidas:N1} / {plan.carbs:N1}g";
            lblGrasas.Text = $"🥑 Grasas: {grasConsumidas:N1} / {plan.grasa:N1}g";

            string estadoHoy = _usuario.ObtenerEstadoCumplimiento(kcalConsumidas);

            if (estadoHoy == "Logro alcanzado")
            {
                lblKcalObjetivo.Text = $"✅ {estadoHoy} ({kcalConsumidas:N0} kcal)";
                lblKcalObjetivo.ForeColor = Color.Green;
            }
            else if (estadoHoy == "Te excediste hoy")
            {
                double exceso = kcalConsumidas - plan.kcalFinales;
                lblKcalObjetivo.Text = $"⚠️ {estadoHoy} (+{exceso:N0} kcal)";
                lblKcalObjetivo.ForeColor = Color.Red;
            }
            else
            {
                double faltante = plan.kcalFinales - kcalConsumidas;
                lblKcalObjetivo.Text = $"Faltan {faltante:N0} kcal para la meta";
                lblKcalObjetivo.ForeColor = Color.Black;
            }

            lblEstadoFisico.Text = $"Estado actual: {imc:F2} ({_usuario.ObtenerEstadoSalud()})";

            int diasCumplidos = todosLosMenus
                .Where(m => m.Fecha.Month == DateTime.Today.Month && m.Fecha.Year == DateTime.Today.Year)
                .GroupBy(m => m.Fecha.Date)
                .Select(grupo => grupo.Sum(x => x.Calorias))
                .Count(totalKcalDia => _usuario.EsMetaCumplida(totalKcalDia));

            lblRecomendacion.Text = $"📊 Este mes: {diasCumplidos} días con Meta Lograda.";
            lblRecomendacion.ForeColor = Color.DarkBlue;
        }

        private void ActualizarEstadoVisual(double imc)
        {
            if (imc < 18.5) { lblEstadoFisico.Text = "Bajo peso"; lblEstadoFisico.ForeColor = Color.Orange; }
            else if (imc < 24.9) { lblEstadoFisico.Text = "Peso normal"; lblEstadoFisico.ForeColor = Color.Green; }
            else if (imc < 29.9) { lblEstadoFisico.Text = "Sobrepeso"; lblEstadoFisico.ForeColor = Color.Goldenrod; }
            else { lblEstadoFisico.Text = "Obesidad"; lblEstadoFisico.ForeColor = Color.Red; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmMenu ventanaMenu = new FrmMenu(this._usuario);
            ventanaMenu.ShowDialog();
            MostrarInfoDetallada();
        }

        private void label5_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void lblBienvenida_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void lblKcalObjetivo_Click(object sender, EventArgs e) { }
    }
}