namespace NutricionEnTusManos.Views
{
    partial class FrmMenu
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
            cmbTiempos = new ComboBox();
            cmbAlimentos = new ComboBox();
            numCantidad = new NumericUpDown();
            btnAgregar = new Button();
            dgvMenu = new DataGridView();
            lblTotalKcal = new Label();
            lblTotalProt = new Label();
            lblTotalCarb = new Label();
            lblTotalGrasa = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnVerHistorial = new Button();
            dtpFechaMenu = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            SuspendLayout();
            // 
            // cmbTiempos
            // 
            cmbTiempos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTiempos.FormattingEnabled = true;
            cmbTiempos.Items.AddRange(new object[] { "Desayuno", "Merienda AM", "Almuerzo", "Merienda PM", "Cena" });
            cmbTiempos.Location = new Point(37, 62);
            cmbTiempos.Margin = new Padding(4, 3, 4, 3);
            cmbTiempos.Name = "cmbTiempos";
            cmbTiempos.Size = new Size(294, 33);
            cmbTiempos.TabIndex = 0;
            // 
            // cmbAlimentos
            // 
            cmbAlimentos.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbAlimentos.FormattingEnabled = true;
            cmbAlimentos.Location = new Point(37, 177);
            cmbAlimentos.Margin = new Padding(4, 3, 4, 3);
            cmbAlimentos.Name = "cmbAlimentos";
            cmbAlimentos.Size = new Size(294, 33);
            cmbAlimentos.TabIndex = 1;
            // 
            // numCantidad
            // 
            numCantidad.Location = new Point(115, 307);
            numCantidad.Margin = new Padding(4, 3, 4, 3);
            numCantidad.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(109, 31);
            numCantidad.TabIndex = 2;
            numCantidad.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.LightCoral;
            btnAgregar.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(51, 384);
            btnAgregar.Margin = new Padding(4, 3, 4, 3);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(259, 88);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar al Menu";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgvMenu
            // 
            dgvMenu.BackgroundColor = Color.LightCoral;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Location = new Point(437, 83);
            dgvMenu.Margin = new Padding(4, 3, 4, 3);
            dgvMenu.Name = "dgvMenu";
            dgvMenu.RowHeadersWidth = 62;
            dgvMenu.Size = new Size(1058, 486);
            dgvMenu.TabIndex = 4;
            // 
            // lblTotalKcal
            // 
            lblTotalKcal.AutoSize = true;
            lblTotalKcal.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            lblTotalKcal.ForeColor = Color.Tomato;
            lblTotalKcal.Location = new Point(449, 638);
            lblTotalKcal.Margin = new Padding(4, 0, 4, 0);
            lblTotalKcal.Name = "lblTotalKcal";
            lblTotalKcal.Size = new Size(150, 27);
            lblTotalKcal.TabIndex = 5;
            lblTotalKcal.Text = "Total Calorias";
            // 
            // lblTotalProt
            // 
            lblTotalProt.AutoSize = true;
            lblTotalProt.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            lblTotalProt.ForeColor = Color.Tomato;
            lblTotalProt.Location = new Point(791, 638);
            lblTotalProt.Margin = new Padding(4, 0, 4, 0);
            lblTotalProt.Name = "lblTotalProt";
            lblTotalProt.Size = new Size(165, 27);
            lblTotalProt.TabIndex = 6;
            lblTotalProt.Text = "Total Proteinas";
            // 
            // lblTotalCarb
            // 
            lblTotalCarb.AutoSize = true;
            lblTotalCarb.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            lblTotalCarb.ForeColor = Color.Tomato;
            lblTotalCarb.Location = new Point(1098, 638);
            lblTotalCarb.Margin = new Padding(4, 0, 4, 0);
            lblTotalCarb.Name = "lblTotalCarb";
            lblTotalCarb.Size = new Size(212, 27);
            lblTotalCarb.TabIndex = 7;
            lblTotalCarb.Text = "Total Carbohidratos";
            // 
            // lblTotalGrasa
            // 
            lblTotalGrasa.AutoSize = true;
            lblTotalGrasa.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            lblTotalGrasa.ForeColor = Color.Tomato;
            lblTotalGrasa.Location = new Point(1412, 638);
            lblTotalGrasa.Margin = new Padding(4, 0, 4, 0);
            lblTotalGrasa.Name = "lblTotalGrasa";
            lblTotalGrasa.Size = new Size(137, 27);
            lblTotalGrasa.TabIndex = 8;
            lblTotalGrasa.Text = "Total Grasas";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(88, 34);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(186, 25);
            label1.TabIndex = 9;
            label1.Text = "Tiempo de Comida:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(74, 114);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(215, 25);
            label2.TabIndex = 10;
            label2.Text = "Seleccionar Alimentos:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(88, 242);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(178, 50);
            label3.TabIndex = 11;
            label3.Text = "       Cantidad \r\ngramos o unidad):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.LightCoral;
            label4.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(870, 32);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(214, 27);
            label4.TabIndex = 12;
            label4.Text = "Resumen del Menu ";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.IndianRed;
            btnEliminar.ForeColor = SystemColors.ButtonHighlight;
            btnEliminar.Location = new Point(102, 638);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(208, 59);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar Alimento";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.IndianRed;
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(102, 734);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(208, 60);
            btnEditar.TabIndex = 14;
            btnEditar.Text = "Editar Registro";
            btnEditar.TextImageRelation = TextImageRelation.TextAboveImage;
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnVerHistorial
            // 
            btnVerHistorial.BackColor = Color.IndianRed;
            btnVerHistorial.ForeColor = Color.White;
            btnVerHistorial.Location = new Point(855, 728);
            btnVerHistorial.Name = "btnVerHistorial";
            btnVerHistorial.Size = new Size(295, 73);
            btnVerHistorial.TabIndex = 15;
            btnVerHistorial.Text = "Ver Historial Completo";
            btnVerHistorial.UseVisualStyleBackColor = false;
            btnVerHistorial.Click += btnVerHistorial_Click;
            // 
            // dtpFechaMenu
            // 
            dtpFechaMenu.Location = new Point(37, 538);
            dtpFechaMenu.Name = "dtpFechaMenu";
            dtpFechaMenu.Size = new Size(349, 31);
            dtpFechaMenu.TabIndex = 16;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1595, 837);
            Controls.Add(dtpFechaMenu);
            Controls.Add(btnVerHistorial);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTotalGrasa);
            Controls.Add(lblTotalCarb);
            Controls.Add(lblTotalProt);
            Controls.Add(lblTotalKcal);
            Controls.Add(dgvMenu);
            Controls.Add(btnAgregar);
            Controls.Add(numCantidad);
            Controls.Add(cmbAlimentos);
            Controls.Add(cmbTiempos);
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmMenu";
            Text = "FrmMenu";
            Load += FrmMenu_Load;
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTiempos;
        private ComboBox cmbAlimentos;
        private NumericUpDown numCantidad;
        private Button btnAgregar;
        private DataGridView dgvMenu;
        private Label lblTotalKcal;
        private Label lblTotalProt;
        private Label lblTotalCarb;
        private Label lblTotalGrasa;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnVerHistorial;
        private DateTimePicker dtpFechaMenu;
    }
}