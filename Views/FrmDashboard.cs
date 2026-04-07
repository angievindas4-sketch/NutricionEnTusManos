using System;
using System.Drawing;
using System.Windows.Forms;
using NutricionEnTusManos.Models;

namespace NutricionEnTusManos.Views
{
    public partial class FrmDashboard : Form
    {
        private Usuario _usuario;

        public FrmDashboard(Usuario usuario)
        {
            InitializeComponent();
            this._usuario = usuario;
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            if (_usuario != null)
            {
                // 1. CONFIGURACIÓN DE BIENVENIDA
                lblBienvenida.AutoSize = true;
                lblBienvenida.Text = $"¡Hola, {_usuario.Nombre}!";
                lblBienvenida.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblBienvenida.Location = new Point(10, 10);
                lblBienvenida.BringToFront();

                // 2. CARGA DE DATOS BÁSICOS (Cuadro Rosado)
                lblPeso.Text = $"{_usuario.Peso} kg";
                lblAltura.Text = $"{_usuario.Altura} m";

                double imc = _usuario.CalcularIMC();
                lblIMC.Text = imc.ToString("F2");
                //lblDieta.Text = $"Tu plan: {_usuario.Objetivo}";

                ActualizarEstadoVisual(imc);

                // 3. CARGA DE TARJETAS INFORMATIVAS
                MostrarInfoDetallada();
            }
        }

        // === MÉTODO ACTUALIZADO: PASO A PASO PARA MACROS Y CALORÍAS ===
        private void MostrarInfoDetallada()
        {
            // 1. Calculamos el plan según el objetivo (Perder, Ganar o Mantener)
            var plan = _usuario.CalcularPlanPersonalizado();
            double imc = _usuario.CalcularIMC();

            // 2. Actualizamos la Tarjeta de Macros (Cuadro inferior izquierdo)
            lblProteinas.Text = $"🥩 Proteínas: {plan.prot:N1}g";
            lblCarbohidratos.Text = $"🍞 Carbos: {plan.carbs:N1}g";
            lblGrasas.Text = $"🥑 Grasas: {plan.grasa:N1}g";

            // 3. Actualizamos la Tarjeta de Calorías y Estado
            lblKcalObjetivo.Text = $"{plan.kcalFinales:N0} kcal";
            lblEstadoFisico.Text = $"Estado actual: {imc:F2} ({_usuario.ObtenerEstadoSalud()})";

            // Texto descriptivo adicional si lo usas
            lblRecomendacion.Text = $"Basado en tu estilo de vida: {_usuario.Actividad}";
        }

        private void ActualizarEstadoVisual(double imc)
        {
            if (imc < 18.5)
            {
                lblEstadoFisico.Text = "Bajo peso";
                lblEstadoFisico.ForeColor = Color.Orange;
            }
            else if (imc < 24.9)
            {
                lblEstadoFisico.Text = "Peso normal";
                lblEstadoFisico.ForeColor = Color.Green;
            }
            else if (imc < 29.9)
            {
                lblEstadoFisico.Text = "Sobrepeso";
                lblEstadoFisico.ForeColor = Color.Goldenrod;
            }
            else
            {
                lblEstadoFisico.Text = "Obesidad";
                lblEstadoFisico.ForeColor = Color.Red;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmMenu ventanaMenu = new FrmMenu(this._usuario);
            ventanaMenu.ShowDialog();

            // Refrescamos los cálculos por si el usuario agregó alimentos
            MostrarInfoDetallada();
        }

        // Métodos de eventos
        private void label5_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void lblBienvenida_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void lblKcalObjetivo_Click(object sender, EventArgs e)
        {

        }
    }
}