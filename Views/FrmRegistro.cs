using NutricionEnTusManos.Models;
using NutricionEnTusManos.Services;
using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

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
                // 1. VALIDACIÓN: Que no falte información básica
                if (string.IsNullOrWhiteSpace(txtNuevoUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtNuevaPassword.Text) ||
                    string.IsNullOrWhiteSpace(cmbSexo.Text) ||
                    string.IsNullOrWhiteSpace(cmbObjetivo.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Campos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // 2. CREACIÓN DEL OBJETO
                Usuario nuevoUsuario = new Usuario
                {
                    Cuenta = txtNuevoUsuario.Text.Trim(),
                    Password = txtNuevaPassword.Text.Trim(),
                    Nombre = txtNuevoUsuario.Text.Trim(),
                    Peso = double.Parse(txtPeso.Text),
                    Altura = double.Parse(txtAltura.Text),
                    Edad = int.Parse(txtEdad.Text),

                    // Agregamos el ? antes del ToString para quitar las advertencias verdes
                    Sexo = (Genero)Enum.Parse(typeof(Genero), cmbSexo.SelectedItem?.ToString() ?? "Femenino"),
                    Objetivo = (ObjetivoNutricional)Enum.Parse(typeof(ObjetivoNutricional), cmbObjetivo.SelectedItem?.ToString() ?? "Mantener"),
                    Actividad = (NivelActividad)Enum.Parse(typeof(NivelActividad), cmbActividad.SelectedItem?.ToString() ?? "Moderado"),
                    TipoDieta = cmbDieta.SelectedItem?.ToString() ?? "Equilibrada"
                };

                // 3. GUARDADO: Usamos el servicio de archivos
                FileService servicio = new FileService();
                servicio.GuardarUsuario(nuevoUsuario);

                // 4. CÁLCULOS INMEDIATOS (POO)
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
            catch (Exception)
            {
                MessageBox.Show("Error: Verifique que seleccionó una opción en todos los menús.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para el checkbox de mostrar contraseña
        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            // Si está marcado, quitamos los puntitos (carácter nulo \0)
            // Si no está marcado, le ponemos el puntito del sistema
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

            //cmbDieta.Items.AddRange(new string[] { "Equilibrada", "Keto", "Vegana" });

            // Cambiamos 0 por -1 para que aparezcan vacíos al inicio
            cmbSexo.SelectedIndex = -1;
            cmbObjetivo.SelectedIndex = -1;
            cmbActividad.SelectedIndex = -1;
            cmbDieta.SelectedIndex = -1;
        }
    }
}