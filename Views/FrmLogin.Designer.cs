namespace NutricionEnTusManos.Views
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            lblUsuario = new Label();
            lblContraseña = new Label();
            btnIngresar = new Button();
            panel1 = new Panel();
            linkLabel1 = new LinkLabel();
            chkMostrarLogin = new CheckBox();
            SuspendLayout();
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(600, 130);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(250, 35);
            txtUsuario.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(600, 240);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(250, 35);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(600, 100);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(90, 28);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Location = new Point(600, 210);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(125, 28);
            lblContraseña.TabIndex = 3;
            lblContraseña.Text = "Contraseña";
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.LightCoral;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Location = new Point(600, 330);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(250, 60);
            btnIngresar.TabIndex = 4;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(500, 539);
            panel1.TabIndex = 5;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Poor Richard", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.LinkColor = Color.FromArgb(255, 128, 128);
            linkLabel1.Location = new Point(633, 438);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(171, 46);
            linkLabel1.TabIndex = 6;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "¿No tienes cuenta? \r\n   Regístrate aquí";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // chkMostrarLogin
            // 
            chkMostrarLogin.AutoSize = true;
            chkMostrarLogin.Font = new Font("Poor Richard", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkMostrarLogin.Location = new Point(637, 281);
            chkMostrarLogin.Name = "chkMostrarLogin";
            chkMostrarLogin.Size = new Size(167, 23);
            chkMostrarLogin.TabIndex = 7;
            chkMostrarLogin.Text = "Mostrar contraseña";
            chkMostrarLogin.UseVisualStyleBackColor = true;
            chkMostrarLogin.CheckedChanged += chkMostrarLogin_CheckedChanged;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(964, 539);
            Controls.Add(chkMostrarLogin);
            Controls.Add(linkLabel1);
            Controls.Add(panel1);
            Controls.Add(btnIngresar);
            Controls.Add(lblContraseña);
            Controls.Add(lblUsuario);
            Controls.Add(txtPassword);
            Controls.Add(txtUsuario);
            Font = new Font("Poor Richard", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio de Sesión - Nutrición en tus Manos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsuario;
        private TextBox txtPassword;
        private Label lblUsuario;
        private Label lblContraseña;
        private Button btnIngresar;
        private Panel panel1;
        private LinkLabel linkLabel1;
        private CheckBox chkMostrarLogin;
    }
}