namespace NutricionEnTusManos.Views
{
    partial class FrmDashboard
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
            lblBienvenida = new Label();
            lblPeso = new Label();
            lblAltura = new Label();
            lblIMC = new Label();
            lblEstadoFisico = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panelMacros = new Panel();
            lblGrasas = new Label();
            lblCarbohidratos = new Label();
            lblProteinas = new Label();
            btnAbrirMenu = new Button();
            panel3 = new Panel();
            label1 = new Label();
            lblKcalObjetivo = new Label();
            lblRecomendacion = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panelMacros.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Location = new Point(14, 25);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(114, 42);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "¡Hola!";
            lblBienvenida.Click += lblBienvenida_Click;
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPeso.Location = new Point(153, 36);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(88, 31);
            lblPeso.TabIndex = 1;
            lblPeso.Text = "0.0 kg";
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAltura.Location = new Point(153, 93);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(82, 31);
            lblAltura.TabIndex = 2;
            lblAltura.Text = "0.0 m";
            // 
            // lblIMC
            // 
            lblIMC.AutoSize = true;
            lblIMC.Font = new Font("Microsoft YaHei", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIMC.Location = new Point(115, 148);
            lblIMC.Name = "lblIMC";
            lblIMC.Size = new Size(193, 96);
            lblIMC.TabIndex = 3;
            lblIMC.Text = "0.00";
            // 
            // lblEstadoFisico
            // 
            lblEstadoFisico.AutoSize = true;
            lblEstadoFisico.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstadoFisico.Location = new Point(30, 263);
            lblEstadoFisico.Name = "lblEstadoFisico";
            lblEstadoFisico.Size = new Size(238, 31);
            lblEstadoFisico.TabIndex = 4;
            lblEstadoFisico.Text = "Estado Nutricional";
            lblEstadoFisico.Click += label5_Click;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(lblBienvenida);
            panel1.Font = new Font("Microsoft YaHei", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(539, 82);
            panel1.TabIndex = 7;
            panel1.Paint += panel1_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.MistyRose;
            panel2.Controls.Add(lblPeso);
            panel2.Controls.Add(lblAltura);
            panel2.Controls.Add(lblIMC);
            panel2.Controls.Add(lblEstadoFisico);
            panel2.Font = new Font("Microsoft YaHei", 9F);
            panel2.Location = new Point(12, 327);
            panel2.Name = "panel2";
            panel2.Size = new Size(439, 311);
            panel2.TabIndex = 8;
            // 
            // panelMacros
            // 
            panelMacros.BackColor = Color.MistyRose;
            panelMacros.Controls.Add(lblGrasas);
            panelMacros.Controls.Add(lblCarbohidratos);
            panelMacros.Controls.Add(lblProteinas);
            panelMacros.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelMacros.Location = new Point(601, 61);
            panelMacros.Name = "panelMacros";
            panelMacros.Size = new Size(379, 213);
            panelMacros.TabIndex = 9;
            // 
            // lblGrasas
            // 
            lblGrasas.AutoSize = true;
            lblGrasas.Location = new Point(97, 160);
            lblGrasas.Name = "lblGrasas";
            lblGrasas.Size = new Size(150, 27);
            lblGrasas.TabIndex = 2;
            lblGrasas.Text = "\U0001f951 Grasas: 0g";
            // 
            // lblCarbohidratos
            // 
            lblCarbohidratos.AutoSize = true;
            lblCarbohidratos.Location = new Point(97, 97);
            lblCarbohidratos.Name = "lblCarbohidratos";
            lblCarbohidratos.Size = new Size(152, 27);
            lblCarbohidratos.TabIndex = 1;
            lblCarbohidratos.Text = "🍞 Carbos: 0g";
            // 
            // lblProteinas
            // 
            lblProteinas.AutoSize = true;
            lblProteinas.Location = new Point(85, 34);
            lblProteinas.Name = "lblProteinas";
            lblProteinas.Size = new Size(178, 27);
            lblProteinas.TabIndex = 0;
            lblProteinas.Text = "\U0001f969 Proteínas: 0g";
            // 
            // btnAbrirMenu
            // 
            btnAbrirMenu.BackColor = Color.RosyBrown;
            btnAbrirMenu.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAbrirMenu.ForeColor = SystemColors.ButtonHighlight;
            btnAbrirMenu.Location = new Point(603, 536);
            btnAbrirMenu.Name = "btnAbrirMenu";
            btnAbrirMenu.Size = new Size(327, 102);
            btnAbrirMenu.TabIndex = 10;
            btnAbrirMenu.Text = "Gestionar mi Menú Diario";
            btnAbrirMenu.UseVisualStyleBackColor = false;
            btnAbrirMenu.Click += button1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.MistyRose;
            panel3.Controls.Add(label1);
            panel3.Controls.Add(lblKcalObjetivo);
            panel3.Location = new Point(475, 315);
            panel3.Name = "panel3";
            panel3.Size = new Size(551, 170);
            panel3.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(165, 22);
            label1.Name = "label1";
            label1.Size = new Size(233, 27);
            label1.TabIndex = 1;
            label1.Text = "Meta Diaria de Calorías";
            // 
            // lblKcalObjetivo
            // 
            lblKcalObjetivo.AutoSize = true;
            lblKcalObjetivo.Font = new Font("Microsoft YaHei", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKcalObjetivo.Location = new Point(211, 66);
            lblKcalObjetivo.Name = "lblKcalObjetivo";
            lblKcalObjetivo.Size = new Size(244, 94);
            lblKcalObjetivo.TabIndex = 0;
            lblKcalObjetivo.Text = " Meta Diaria\r\n de Calorías";
            lblKcalObjetivo.TextAlign = ContentAlignment.TopCenter;
            lblKcalObjetivo.Click += lblKcalObjetivo_Click;
            // 
            // lblRecomendacion
            // 
            lblRecomendacion.AutoSize = true;
            lblRecomendacion.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecomendacion.Location = new Point(68, 185);
            lblRecomendacion.Name = "lblRecomendacion";
            lblRecomendacion.Size = new Size(288, 27);
            lblRecomendacion.TabIndex = 12;
            lblRecomendacion.Text = "Cargando recomendación...";
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1074, 675);
            Controls.Add(lblRecomendacion);
            Controls.Add(panel3);
            Controls.Add(btnAbrirMenu);
            Controls.Add(panelMacros);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmDashboard";
            Text = "FrmDashboard";
            Load += FrmDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelMacros.ResumeLayout(false);
            panelMacros.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Label lblPeso;
        private Label lblAltura;
        private Label lblIMC;
        private Label lblEstadoFisico;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Panel panel2;
        private Panel panelMacros;
        private Button btnAbrirMenu;
        private Label lblGrasas;
        private Label lblCarbohidratos;
        private Label lblProteinas;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Panel panel3;
        private Label lblKcalObjetivo;
        private Label lblRecomendacion;
        private Label label1;
    }
}