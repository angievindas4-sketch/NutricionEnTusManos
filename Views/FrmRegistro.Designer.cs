namespace NutricionEnTusManos.Views
{
    partial class FrmRegistro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistro));
            btnGuardar = new Button();
            txtNuevoUsuario = new TextBox();
            txtNuevaPassword = new TextBox();
            txtPeso = new TextBox();
            txtAltura = new TextBox();
            cmbDieta = new ComboBox();
            lblNuevoUsuario = new Label();
            lblNuevaPass = new Label();
            lblPeso = new Label();
            lblAltura = new Label();
            lblDieta = new Label();
            panel1 = new Panel();
            chkMostrar = new CheckBox();
            txtEdad = new TextBox();
            label1 = new Label();
            label2 = new Label();
            cmbSexo = new ComboBox();
            cmbObjetivo = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            cmbActividad = new ComboBox();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.LightCoral;
            btnGuardar.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(746, 48);
            btnGuardar.Margin = new Padding(4, 3, 4, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(257, 121);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Crear Cuenta";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtNuevoUsuario
            // 
            txtNuevoUsuario.Location = new Point(57, 64);
            txtNuevoUsuario.Margin = new Padding(4, 3, 4, 3);
            txtNuevoUsuario.Name = "txtNuevoUsuario";
            txtNuevoUsuario.Size = new Size(208, 34);
            txtNuevoUsuario.TabIndex = 1;
            // 
            // txtNuevaPassword
            // 
            txtNuevaPassword.Location = new Point(314, 61);
            txtNuevaPassword.Margin = new Padding(4, 3, 4, 3);
            txtNuevaPassword.Name = "txtNuevaPassword";
            txtNuevaPassword.Size = new Size(208, 34);
            txtNuevaPassword.TabIndex = 2;
            txtNuevaPassword.UseSystemPasswordChar = true;
            // 
            // txtPeso
            // 
            txtPeso.ForeColor = SystemColors.ActiveCaptionText;
            txtPeso.Location = new Point(44, 334);
            txtPeso.Margin = new Padding(4, 3, 4, 3);
            txtPeso.Name = "txtPeso";
            txtPeso.PlaceholderText = "(Ej: 70)";
            txtPeso.Size = new Size(208, 34);
            txtPeso.TabIndex = 3;
            txtPeso.TextAlign = HorizontalAlignment.Center;
            // 
            // txtAltura
            // 
            txtAltura.ForeColor = SystemColors.ActiveCaptionText;
            txtAltura.Location = new Point(314, 334);
            txtAltura.Margin = new Padding(4, 3, 4, 3);
            txtAltura.Name = "txtAltura";
            txtAltura.PlaceholderText = "(Ej: 1.75)";
            txtAltura.Size = new Size(208, 34);
            txtAltura.TabIndex = 4;
            txtAltura.TextAlign = HorizontalAlignment.Center;
            // 
            // cmbDieta
            // 
            cmbDieta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDieta.FormattingEnabled = true;
            cmbDieta.Items.AddRange(new object[] { "Equilibrada", "Baja en Carbohidratos", "Alta en Proteinas" });
            cmbDieta.Location = new Point(153, 600);
            cmbDieta.Margin = new Padding(4, 3, 4, 3);
            cmbDieta.Name = "cmbDieta";
            cmbDieta.Size = new Size(288, 35);
            cmbDieta.TabIndex = 5;
            // 
            // lblNuevoUsuario
            // 
            lblNuevoUsuario.AutoSize = true;
            lblNuevoUsuario.Location = new Point(57, 30);
            lblNuevoUsuario.Margin = new Padding(4, 0, 4, 0);
            lblNuevoUsuario.Name = "lblNuevoUsuario";
            lblNuevoUsuario.Size = new Size(216, 27);
            lblNuevoUsuario.TabIndex = 6;
            lblNuevoUsuario.Text = "Nombre de Usuario:";
            // 
            // lblNuevaPass
            // 
            lblNuevaPass.AutoSize = true;
            lblNuevaPass.Location = new Point(362, 30);
            lblNuevaPass.Margin = new Padding(4, 0, 4, 0);
            lblNuevaPass.Name = "lblNuevaPass";
            lblNuevaPass.Size = new Size(132, 27);
            lblNuevaPass.TabIndex = 7;
            lblNuevaPass.Text = "Contraseña:";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Location = new Point(92, 296);
            lblPeso.Margin = new Padding(4, 0, 4, 0);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(113, 27);
            lblPeso.TabIndex = 8;
            lblPeso.Text = "Peso (kg):";
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.Location = new Point(362, 296);
            lblAltura.Margin = new Padding(4, 0, 4, 0);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(122, 27);
            lblAltura.TabIndex = 9;
            lblAltura.Text = "Altura (m):";
            // 
            // lblDieta
            // 
            lblDieta.AutoSize = true;
            lblDieta.Location = new Point(221, 558);
            lblDieta.Margin = new Padding(4, 0, 4, 0);
            lblDieta.Name = "lblDieta";
            lblDieta.Size = new Size(154, 27);
            lblDieta.TabIndex = 10;
            lblDieta.Text = "Tipo de Dieta:";
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Location = new Point(638, 225);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(509, 653);
            panel1.TabIndex = 11;
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.Font = new Font("Microsoft YaHei", 7F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkMostrar.Location = new Point(335, 100);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(172, 23);
            chkMostrar.TabIndex = 12;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.UseVisualStyleBackColor = true;
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(44, 217);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(208, 34);
            txtEdad.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(112, 170);
            label1.Name = "label1";
            label1.Size = new Size(67, 27);
            label1.TabIndex = 14;
            label1.Text = "Edad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(386, 170);
            label2.Name = "label2";
            label2.Size = new Size(67, 27);
            label2.TabIndex = 15;
            label2.Text = "Sexo:";
            // 
            // cmbSexo
            // 
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Items.AddRange(new object[] { "Femenino", "Masculino" });
            cmbSexo.Location = new Point(314, 217);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(208, 35);
            cmbSexo.TabIndex = 16;
            // 
            // cmbObjetivo
            // 
            cmbObjetivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbObjetivo.FormattingEnabled = true;
            cmbObjetivo.Items.AddRange(new object[] { "Perder Grasa", "Ganar Masa", "Mantener " });
            cmbObjetivo.Location = new Point(44, 467);
            cmbObjetivo.Name = "cmbObjetivo";
            cmbObjetivo.Size = new Size(208, 35);
            cmbObjetivo.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(104, 421);
            label3.Name = "label3";
            label3.Size = new Size(104, 27);
            label3.TabIndex = 18;
            label3.Text = "Objetivo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(317, 421);
            label4.Name = "label4";
            label4.Size = new Size(203, 27);
            label4.TabIndex = 19;
            label4.Text = "Nivel de Actividad:";
            // 
            // cmbActividad
            // 
            cmbActividad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActividad.FormattingEnabled = true;
            cmbActividad.Items.AddRange(new object[] { "Sedentario", "Moderado ", "Activo" });
            cmbActividad.Location = new Point(314, 467);
            cmbActividad.Name = "cmbActividad";
            cmbActividad.Size = new Size(208, 35);
            cmbActividad.TabIndex = 20;
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(13F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1093, 658);
            Controls.Add(cmbActividad);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cmbObjetivo);
            Controls.Add(cmbSexo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEdad);
            Controls.Add(chkMostrar);
            Controls.Add(panel1);
            Controls.Add(lblDieta);
            Controls.Add(lblAltura);
            Controls.Add(lblPeso);
            Controls.Add(lblNuevaPass);
            Controls.Add(lblNuevoUsuario);
            Controls.Add(cmbDieta);
            Controls.Add(txtAltura);
            Controls.Add(txtPeso);
            Controls.Add(txtNuevaPassword);
            Controls.Add(txtNuevoUsuario);
            Controls.Add(btnGuardar);
            Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmRegistro";
            Text = "FrmRegistro";
            Load += FrmRegistro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private TextBox txtNuevoUsuario;
        private TextBox txtNuevaPassword;
        private TextBox txtPeso;
        private TextBox txtAltura;
        private ComboBox cmbDieta;
        private Label lblNuevoUsuario;
        private Label lblNuevaPass;
        private Label lblPeso;
        private Label lblAltura;
        private Label lblDieta;
        private Panel panel1;
        private CheckBox chkMostrar;
        private TextBox txtEdad;
        private Label label1;
        private Label label2;
        private ComboBox cmbSexo;
        private ComboBox cmbObjetivo;
        private Label label3;
        private Label label4;
        private ComboBox cmbActividad;
    }
}