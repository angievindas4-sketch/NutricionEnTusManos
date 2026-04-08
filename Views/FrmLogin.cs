using System;
using System.Windows.Forms;
using NutricionEnTusManos.Models;
using NutricionEnTusManos.Controllers;

namespace NutricionEnTusManos.Views
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // Sanitización de entradas: captura de credenciales omitiendo espacios accidentales
            string cuenta = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            try
            {
                // Instancia de la capa de control para gestionar la lógica de autenticación
                LoginController loginController = new LoginController();

                // Validación de identidad comparando las credenciales con el repositorio de datos
                Usuario usuarioLogueado = loginController.Autenticar(cuenta, password);

                if (usuarioLogueado != null)
                {
                    // Confirmación visual de inicio de sesión exitoso
                    MessageBox.Show($"¡Bienvenido/a, {usuarioLogueado.Nombre}!\nSesión iniciada correctamente.",
                                    "Acceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Inicialización del Dashboard inyectando el objeto Usuario para persistir la sesión
                    FrmDashboard escritorio = new FrmDashboard(usuarioLogueado);
                    escritorio.Show();

                    // Se oculta el formulario de acceso para optimizar el flujo de la aplicación
                    this.Hide();
                }
                else
                {
                    // Retroalimentación en caso de fallo en las credenciales proporcionadas
                    MessageBox.Show("Usuario o contraseña incorrectos. Intente de nuevo.",
                                    "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                // Bloque de seguridad para capturar errores de sistema y evitar cierres forzados
                MessageBox.Show("Error técnico: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkMostrarLogin_CheckedChanged(object sender, EventArgs e)
        {
            // Gestión de la máscara de protección para la visibilidad de la contraseña
            txtPassword.UseSystemPasswordChar = !chkMostrarLogin.Checked;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Navegación hacia el formulario de creación de nuevas cuentas de usuario
            FrmRegistro ventanaRegistro = new FrmRegistro();
            ventanaRegistro.ShowDialog();
        }
    }
}