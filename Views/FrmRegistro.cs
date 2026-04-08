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
                // Validación de integridad: Asegura que los campos mandatorios no estén vacíos
                if (string.IsNullOrWhiteSpace(txtNuevoUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtNuevaPassword.Text) ||
                    string.IsNullOrWhiteSpace(cmbSexo.Text) ||
                    string.IsNullOrWhiteSpace(cmbObjetivo.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Campos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Instanciación y mapeo del objeto Usuario con los datos capturados en la UI
                Usuario nuevoUsuario = new Usuario
                {
                    Cuenta = txtNuevoUsuario.Text.Trim(),
                    Password = txtNuevaPassword.Text.Trim(),
                    Nombre = txtNuevoUsuario.Text.Trim(),
                    Peso = double.Parse(txtPeso.Text),
                    Altura = double.Parse(txtAltura.Text),
                    Edad = int.Parse(txtEdad.Text),

                    // Conversión de selecciones de la interfaz a tipos enumerados (Enums)
                    Sexo = (Genero)Enum.Parse(typeof(Genero), cmbSexo.SelectedItem?.ToString() ?? "Femenino"),
                    Objetivo = (ObjetivoNutricional)Enum.Parse(typeof(ObjetivoNutricional), cmbObjetivo.SelectedItem?.ToString() ?? "Mantener"),
                    Actividad = (NivelActividad)Enum.Parse(typeof(NivelActividad), cmbActividad.SelectedItem?.ToString() ?? "Moderado"),
                    TipoDieta = cmbDieta.SelectedItem?.ToString() ?? "Equilibrada"
                };

                // Invocación del servicio de archivos para persistir el nuevo registro en el CSV
                FileService servicio = new FileService();
                servicio.GuardarUsuario(nuevoUsuario);

                // Ejecución de lógica de negocio encapsulada en el modelo (Cálculo de métricas)
                double imc = nuevoUsuario.CalcularIMC();
                string estado = nuevoUsuario.ObtenerEstadoSalud();

                MessageBox.Show($"¡Registro Exitoso!\nIMC: {imc:F2}\nEstado: {estado}",
                                "Bienvenido/a", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (FormatException)
            {
                // Manejo de excepciones para entradas numéricas inválidas
                MessageBox.Show("Asegúrese de que Edad, Peso y Altura sean números válidos.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Error: Verifique que seleccionó una opción en todos los menús.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            // Control dinámico de la visibilidad de caracteres en el campo de contraseña
            if (chkMostrar.Checked)
            {
                txtNuevaPassword.UseSystemPasswordChar = false;
                txtNuevaPassword.PasswordChar = '\0'; // Revela el texto plano
            }
            else
            {
                txtNuevaPassword.UseSystemPasswordChar = true; // Encripta visualmente la entrada
            }
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            // Carga dinámica de los Enums definidos en el modelo hacia los ComboBoxes
            cmbSexo.DataSource = Enum.GetValues(typeof(Genero));
            cmbObjetivo.DataSource = Enum.GetValues(typeof(ObjetivoNutricional));
            cmbActividad.DataSource = Enum.GetValues(typeof(NivelActividad));

            // Reinicio de índices para evitar pre-selecciones automáticas al cargar el formulario
            cmbSexo.SelectedIndex = -1;
            cmbObjetivo.SelectedIndex = -1;
            cmbActividad.SelectedIndex = -1;
            cmbDieta.SelectedIndex = -1;
        }
    }
}