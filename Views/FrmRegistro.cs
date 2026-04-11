using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace NutricionEnTusManos.Views
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNuevoUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtNuevaPassword.Text) ||
                    string.IsNullOrWhiteSpace(cmbSexo.Text) ||
                    string.IsNullOrWhiteSpace(cmbObjetivo.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Campos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // UNIFICACIÓN: Usando Clave y NombreCompleto para coincidir con Usuario.cs
                Usuario nuevoUsuario = new Usuario
                {
                    Cuenta = txtNuevoUsuario.Text.Trim(),
                    Clave = txtNuevaPassword.Text.Trim(), // Corregido: antes era Password
                    NombreCompleto = txtNuevoUsuario.Text.Trim(), // Corregido: antes era Nombre
                    Peso = double.Parse(txtPeso.Text),
                    Altura = double.Parse(txtAltura.Text),
                    Edad = int.Parse(txtEdad.Text),
                    Sexo = (Genero)Enum.Parse(typeof(Genero), cmbSexo.SelectedItem?.ToString() ?? "Femenino"),
                    Objetivo = (ObjetivoNutricional)Enum.Parse(typeof(ObjetivoNutricional), cmbObjetivo.SelectedItem?.ToString() ?? "Mantener"),
                    Actividad = (NivelActividad)Enum.Parse(typeof(NivelActividad), cmbActividad.SelectedItem?.ToString() ?? "Moderado"),
                    TipoDieta = cmbDieta.SelectedItem?.ToString() ?? "Estándar"
                };

                FileService servicio = new FileService();
                servicio.GuardarUsuario(nuevoUsuario);

                double imc = nuevoUsuario.CalcularIMC();
                string estado = nuevoUsuario.ObtenerEstadoSalud();

                MessageBox.Show($"¡Registro Exitoso!\nIMC: {imc:F2}\nEstado: {estado}",
                                "Bienvenido/a", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Asegúrese de que Edad, Peso y Altura sean números válidos.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrar.Checked)
            {
                txtNuevaPassword.UseSystemPasswordChar = false;
                txtNuevaPassword.PasswordChar = '\0';
            }
            else
            {
                txtNuevaPassword.UseSystemPasswordChar = true;
            }
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            cmbSexo.DataSource = Enum.GetValues(typeof(Genero));
            cmbObjetivo.DataSource = Enum.GetValues(typeof(ObjetivoNutricional));
            cmbActividad.DataSource = Enum.GetValues(typeof(NivelActividad));

            cmbSexo.SelectedIndex = -1;
            cmbObjetivo.SelectedIndex = -1;
            cmbActividad.SelectedIndex = -1;
            if (cmbDieta.Items.Count > 0) cmbDieta.SelectedIndex = -1;
        }
    }
}