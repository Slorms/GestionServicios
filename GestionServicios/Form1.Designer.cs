namespace GestionServicios
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnClientes = new Button();
            btnEquipos = new Button();
            btnTecnicos = new Button();
            btnServicios = new Button();
            btnRefacciones = new Button();
            btnMovimientosInventario = new Button();
            btnOrdenesServicio = new Button();
            btnConsultaOrdenes = new Button();
            btnAgendaServicios = new Button();
            btnDashboard = new Button();
            btnConfiguracion = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox11 = new PictureBox();
            btnImportarRefacciones = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(36, 50, 71);
            btnClientes.Cursor = Cursors.Hand;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnClientes.ForeColor = Color.White;
            btnClientes.Location = new Point(49, 66);
            btnClientes.Margin = new Padding(3, 5, 3, 5);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(350, 60);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "&Gestión de clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnEquipos
            // 
            btnEquipos.BackColor = Color.FromArgb(36, 50, 71);
            btnEquipos.Cursor = Cursors.Hand;
            btnEquipos.FlatStyle = FlatStyle.Flat;
            btnEquipos.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEquipos.ForeColor = Color.White;
            btnEquipos.Location = new Point(49, 163);
            btnEquipos.Margin = new Padding(3, 5, 3, 5);
            btnEquipos.Name = "btnEquipos";
            btnEquipos.Size = new Size(350, 60);
            btnEquipos.TabIndex = 1;
            btnEquipos.Text = "&Gestión de equipos";
            btnEquipos.UseVisualStyleBackColor = false;
            btnEquipos.Click += btnEquipos_Click;
            // 
            // btnTecnicos
            // 
            btnTecnicos.BackColor = Color.FromArgb(36, 50, 71);
            btnTecnicos.Cursor = Cursors.Hand;
            btnTecnicos.FlatStyle = FlatStyle.Flat;
            btnTecnicos.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnTecnicos.ForeColor = Color.White;
            btnTecnicos.Location = new Point(426, 66);
            btnTecnicos.Margin = new Padding(3, 5, 3, 5);
            btnTecnicos.Name = "btnTecnicos";
            btnTecnicos.Size = new Size(350, 60);
            btnTecnicos.TabIndex = 2;
            btnTecnicos.Text = "&Gestión de técnicos";
            btnTecnicos.UseVisualStyleBackColor = false;
            btnTecnicos.Click += btnTecnicos_Click;
            // 
            // btnServicios
            // 
            btnServicios.BackColor = Color.FromArgb(36, 50, 71);
            btnServicios.Cursor = Cursors.Hand;
            btnServicios.FlatStyle = FlatStyle.Flat;
            btnServicios.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnServicios.ForeColor = Color.White;
            btnServicios.Location = new Point(49, 261);
            btnServicios.Margin = new Padding(3, 5, 3, 5);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(350, 60);
            btnServicios.TabIndex = 3;
            btnServicios.Text = "&Gestión de servicios";
            btnServicios.UseVisualStyleBackColor = false;
            btnServicios.Click += btnServicios_Click;
            // 
            // btnRefacciones
            // 
            btnRefacciones.BackColor = Color.FromArgb(36, 50, 71);
            btnRefacciones.Cursor = Cursors.Hand;
            btnRefacciones.FlatStyle = FlatStyle.Flat;
            btnRefacciones.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnRefacciones.ForeColor = Color.White;
            btnRefacciones.Location = new Point(49, 353);
            btnRefacciones.Margin = new Padding(3, 5, 3, 5);
            btnRefacciones.Name = "btnRefacciones";
            btnRefacciones.Size = new Size(350, 60);
            btnRefacciones.TabIndex = 4;
            btnRefacciones.Text = "&Gestión de refacciones";
            btnRefacciones.UseVisualStyleBackColor = false;
            btnRefacciones.Click += btnRefacciones_Click;
            // 
            // btnMovimientosInventario
            // 
            btnMovimientosInventario.BackColor = Color.FromArgb(36, 50, 71);
            btnMovimientosInventario.Cursor = Cursors.Hand;
            btnMovimientosInventario.FlatStyle = FlatStyle.Flat;
            btnMovimientosInventario.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnMovimientosInventario.ForeColor = Color.White;
            btnMovimientosInventario.Location = new Point(426, 163);
            btnMovimientosInventario.Margin = new Padding(3, 5, 3, 5);
            btnMovimientosInventario.Name = "btnMovimientosInventario";
            btnMovimientosInventario.Size = new Size(350, 60);
            btnMovimientosInventario.TabIndex = 5;
            btnMovimientosInventario.Text = "&Gestión Movimientos";
            btnMovimientosInventario.UseVisualStyleBackColor = false;
            btnMovimientosInventario.Click += btnMovimientosInventario_Click;
            // 
            // btnOrdenesServicio
            // 
            btnOrdenesServicio.BackColor = Color.FromArgb(36, 50, 71);
            btnOrdenesServicio.Cursor = Cursors.Hand;
            btnOrdenesServicio.FlatStyle = FlatStyle.Flat;
            btnOrdenesServicio.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnOrdenesServicio.ForeColor = Color.White;
            btnOrdenesServicio.Location = new Point(426, 261);
            btnOrdenesServicio.Margin = new Padding(3, 5, 3, 5);
            btnOrdenesServicio.Name = "btnOrdenesServicio";
            btnOrdenesServicio.Size = new Size(350, 60);
            btnOrdenesServicio.TabIndex = 6;
            btnOrdenesServicio.Text = "&Gestión Ordenes Servicio";
            btnOrdenesServicio.UseVisualStyleBackColor = false;
            btnOrdenesServicio.Click += btnOrdenesServicio_Click;
            // 
            // btnConsultaOrdenes
            // 
            btnConsultaOrdenes.BackColor = Color.FromArgb(36, 50, 71);
            btnConsultaOrdenes.Cursor = Cursors.Hand;
            btnConsultaOrdenes.FlatStyle = FlatStyle.Flat;
            btnConsultaOrdenes.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnConsultaOrdenes.ForeColor = Color.White;
            btnConsultaOrdenes.Location = new Point(426, 353);
            btnConsultaOrdenes.Margin = new Padding(3, 5, 3, 5);
            btnConsultaOrdenes.Name = "btnConsultaOrdenes";
            btnConsultaOrdenes.Size = new Size(350, 60);
            btnConsultaOrdenes.TabIndex = 7;
            btnConsultaOrdenes.Text = "&Consultar ordenes";
            btnConsultaOrdenes.UseVisualStyleBackColor = false;
            btnConsultaOrdenes.Click += btnConsultaOrdenes_Click;
            // 
            // btnAgendaServicios
            // 
            btnAgendaServicios.BackColor = Color.FromArgb(36, 50, 71);
            btnAgendaServicios.Cursor = Cursors.Hand;
            btnAgendaServicios.FlatStyle = FlatStyle.Flat;
            btnAgendaServicios.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAgendaServicios.ForeColor = Color.White;
            btnAgendaServicios.Location = new Point(805, 66);
            btnAgendaServicios.Margin = new Padding(3, 5, 3, 5);
            btnAgendaServicios.Name = "btnAgendaServicios";
            btnAgendaServicios.Size = new Size(350, 60);
            btnAgendaServicios.TabIndex = 8;
            btnAgendaServicios.Text = "&Agenda de servicios";
            btnAgendaServicios.UseVisualStyleBackColor = false;
            btnAgendaServicios.Click += btnAgendaServicios_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(36, 50, 71);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(805, 163);
            btnDashboard.Margin = new Padding(3, 5, 3, 5);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(350, 60);
            btnDashboard.TabIndex = 9;
            btnDashboard.Text = "&Panel principal";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.BackColor = Color.FromArgb(36, 50, 71);
            btnConfiguracion.Cursor = Cursors.Hand;
            btnConfiguracion.FlatStyle = FlatStyle.Flat;
            btnConfiguracion.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnConfiguracion.ForeColor = Color.White;
            btnConfiguracion.Location = new Point(805, 261);
            btnConfiguracion.Margin = new Padding(3, 5, 3, 5);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(350, 60);
            btnConfiguracion.TabIndex = 10;
            btnConfiguracion.Text = "&Configuración";
            btnConfiguracion.UseVisualStyleBackColor = false;
            btnConfiguracion.Click += btnConfiguracion_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 10);
            label1.Name = "label1";
            label1.Size = new Size(0, 23);
            label1.TabIndex = 11;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(78, 85);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(33, 29);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(78, 173);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(43, 40);
            pictureBox2.TabIndex = 13;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(455, 83);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(43, 29);
            pictureBox3.TabIndex = 14;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(78, 276);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(43, 43);
            pictureBox4.TabIndex = 15;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(78, 372);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(43, 41);
            pictureBox5.TabIndex = 16;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(455, 184);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(43, 29);
            pictureBox6.TabIndex = 17;
            pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(455, 278);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(43, 43);
            pictureBox7.TabIndex = 18;
            pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(455, 372);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(43, 40);
            pictureBox8.TabIndex = 19;
            pictureBox8.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(848, 85);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(33, 29);
            pictureBox9.TabIndex = 20;
            pictureBox9.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(838, 184);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(43, 29);
            pictureBox10.TabIndex = 21;
            pictureBox10.TabStop = false;
            // 
            // pictureBox11
            // 
            pictureBox11.BackColor = Color.FromArgb(36, 50, 71);
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.Location = new Point(838, 278);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(43, 41);
            pictureBox11.TabIndex = 22;
            pictureBox11.TabStop = false;
            // 
            // btnImportarRefacciones
            // 
            btnImportarRefacciones.BackColor = Color.FromArgb(36, 50, 71);
            btnImportarRefacciones.Cursor = Cursors.Hand;
            btnImportarRefacciones.FlatStyle = FlatStyle.Flat;
            btnImportarRefacciones.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnImportarRefacciones.ForeColor = Color.White;
            btnImportarRefacciones.Location = new Point(805, 352);
            btnImportarRefacciones.Margin = new Padding(3, 5, 3, 5);
            btnImportarRefacciones.Name = "btnImportarRefacciones";
            btnImportarRefacciones.Size = new Size(350, 60);
            btnImportarRefacciones.TabIndex = 23;
            btnImportarRefacciones.Text = "&Importar refacciones";
            btnImportarRefacciones.UseVisualStyleBackColor = false;
            btnImportarRefacciones.Click += btnImportarRefacciones_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1258, 636);
            Controls.Add(btnImportarRefacciones);
            Controls.Add(pictureBox11);
            Controls.Add(pictureBox10);
            Controls.Add(pictureBox9);
            Controls.Add(pictureBox8);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(btnConfiguracion);
            Controls.Add(btnDashboard);
            Controls.Add(btnAgendaServicios);
            Controls.Add(btnConsultaOrdenes);
            Controls.Add(btnOrdenesServicio);
            Controls.Add(btnMovimientosInventario);
            Controls.Add(btnRefacciones);
            Controls.Add(btnServicios);
            Controls.Add(btnTecnicos);
            Controls.Add(btnEquipos);
            Controls.Add(btnClientes);
            Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            ForeColor = SystemColors.ControlText;
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(1276, 683);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClientes;
        private Button btnEquipos;
        private Button btnTecnicos;
        private Button btnServicios;
        private Button btnRefacciones;
        private Button btnMovimientosInventario;
        private Button btnOrdenesServicio;
        private Button btnConsultaOrdenes;
        private Button btnAgendaServicios;
        private Button btnDashboard;
        private Button btnConfiguracion;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
        private PictureBox pictureBox11;
        private Button btnImportarRefacciones;
    }
}
