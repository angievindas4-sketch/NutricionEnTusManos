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
            string cuenta = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            try
            {
                // El controlador ahora cargará la lista completa (hasta 50 o más)
                LoginController loginController = new LoginController();
                Usuario usuarioLogueado = loginController.Autenticar(cuenta, password);

                if (usuarioLogueado != null)
                {
                    MessageBox.Show($"¡Bienvenido/a, {usuarioLogueado.Nombre}!\nSesión iniciada correctamente.",
                                    "Acceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Pasamos el objeto con sus 10 datos al Dashboard
                    FrmDashboard escritorio = new FrmDashboard(usuarioLogueado);
                    escritorio.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos. Intente de nuevo.",
                                    "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error técnico: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkMostrarLogin_CheckedChanged(object sender, EventArgs e)
        {
            // Vinculado al nombre de tu checkbox en el Login
            txtPassword.UseSystemPasswordChar = !chkMostrarLogin.Checked;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegistro ventanaRegistro = new FrmRegistro();
            ventanaRegistro.ShowDialog();
        }
    }
}