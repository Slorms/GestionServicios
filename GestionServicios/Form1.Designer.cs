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
            btnImportarRefacciones = new Button();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(36, 50, 71);
            btnClientes.Cursor = Cursors.Hand;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnClientes.ForeColor = Color.White;
            btnClientes.Image = Properties.Resources.group;
            btnClientes.Location = new Point(29, 48);
            btnClientes.Margin = new Padding(3, 5, 3, 5);
            btnClientes.Name = "btnClientes";
            btnClientes.Padding = new Padding(3, 0, 3, 8);
            btnClientes.Size = new Size(150, 115);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "&Gestión de clientes";
            btnClientes.TextAlign = ContentAlignment.BottomCenter;
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnEquipos
            // 
            btnEquipos.BackColor = Color.FromArgb(36, 50, 71);
            btnEquipos.Cursor = Cursors.Hand;
            btnEquipos.FlatStyle = FlatStyle.Flat;
            btnEquipos.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnEquipos.ForeColor = Color.White;
            btnEquipos.Image = Properties.Resources.devices;
            btnEquipos.Location = new Point(539, 48);
            btnEquipos.Margin = new Padding(3, 5, 3, 5);
            btnEquipos.Name = "btnEquipos";
            btnEquipos.Padding = new Padding(3, 0, 3, 8);
            btnEquipos.Size = new Size(150, 115);
            btnEquipos.TabIndex = 1;
            btnEquipos.Text = "&Gestión de equipos";
            btnEquipos.TextAlign = ContentAlignment.BottomCenter;
            btnEquipos.UseVisualStyleBackColor = false;
            btnEquipos.Click += btnEquipos_Click;
            // 
            // btnTecnicos
            // 
            btnTecnicos.BackColor = Color.FromArgb(36, 50, 71);
            btnTecnicos.Cursor = Cursors.Hand;
            btnTecnicos.FlatStyle = FlatStyle.Flat;
            btnTecnicos.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnTecnicos.ForeColor = Color.White;
            btnTecnicos.Image = Properties.Resources.engineering;
            btnTecnicos.Location = new Point(199, 48);
            btnTecnicos.Margin = new Padding(3, 5, 3, 5);
            btnTecnicos.Name = "btnTecnicos";
            btnTecnicos.Padding = new Padding(3, 0, 3, 8);
            btnTecnicos.Size = new Size(150, 115);
            btnTecnicos.TabIndex = 2;
            btnTecnicos.Text = "&Gestión de técnicos";
            btnTecnicos.TextAlign = ContentAlignment.BottomCenter;
            btnTecnicos.UseVisualStyleBackColor = false;
            btnTecnicos.Click += btnTecnicos_Click;
            // 
            // btnServicios
            // 
            btnServicios.BackColor = Color.FromArgb(36, 50, 71);
            btnServicios.Cursor = Cursors.Hand;
            btnServicios.FlatStyle = FlatStyle.Flat;
            btnServicios.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnServicios.ForeColor = Color.White;
            btnServicios.Image = Properties.Resources.build;
            btnServicios.Location = new Point(369, 183);
            btnServicios.Margin = new Padding(3, 5, 3, 5);
            btnServicios.Name = "btnServicios";
            btnServicios.Padding = new Padding(3, 0, 3, 8);
            btnServicios.Size = new Size(150, 115);
            btnServicios.TabIndex = 3;
            btnServicios.Text = "&Gestión de servicios";
            btnServicios.TextAlign = ContentAlignment.BottomCenter;
            btnServicios.UseVisualStyleBackColor = false;
            btnServicios.Click += btnServicios_Click;
            // 
            // btnRefacciones
            // 
            btnRefacciones.BackColor = Color.FromArgb(36, 50, 71);
            btnRefacciones.Cursor = Cursors.Hand;
            btnRefacciones.FlatStyle = FlatStyle.Flat;
            btnRefacciones.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnRefacciones.ForeColor = Color.White;
            btnRefacciones.Image = Properties.Resources.inventory_2;
            btnRefacciones.Location = new Point(199, 318);
            btnRefacciones.Margin = new Padding(3, 5, 3, 5);
            btnRefacciones.Name = "btnRefacciones";
            btnRefacciones.Padding = new Padding(3, 0, 3, 8);
            btnRefacciones.Size = new Size(150, 115);
            btnRefacciones.TabIndex = 4;
            btnRefacciones.Text = "&Gestión de refacciones";
            btnRefacciones.TextAlign = ContentAlignment.BottomCenter;
            btnRefacciones.UseVisualStyleBackColor = false;
            btnRefacciones.Click += btnRefacciones_Click;
            // 
            // btnMovimientosInventario
            // 
            btnMovimientosInventario.BackColor = Color.FromArgb(36, 50, 71);
            btnMovimientosInventario.Cursor = Cursors.Hand;
            btnMovimientosInventario.FlatStyle = FlatStyle.Flat;
            btnMovimientosInventario.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnMovimientosInventario.ForeColor = Color.White;
            btnMovimientosInventario.Image = Properties.Resources.swap;
            btnMovimientosInventario.Location = new Point(29, 183);
            btnMovimientosInventario.Margin = new Padding(3, 5, 3, 5);
            btnMovimientosInventario.Name = "btnMovimientosInventario";
            btnMovimientosInventario.Padding = new Padding(3, 0, 3, 8);
            btnMovimientosInventario.Size = new Size(150, 115);
            btnMovimientosInventario.TabIndex = 5;
            btnMovimientosInventario.Text = "&Gestión Movimientos";
            btnMovimientosInventario.TextAlign = ContentAlignment.BottomCenter;
            btnMovimientosInventario.UseVisualStyleBackColor = false;
            btnMovimientosInventario.Click += btnMovimientosInventario_Click;
            // 
            // btnOrdenesServicio
            // 
            btnOrdenesServicio.BackColor = Color.FromArgb(36, 50, 71);
            btnOrdenesServicio.Cursor = Cursors.Hand;
            btnOrdenesServicio.FlatStyle = FlatStyle.Flat;
            btnOrdenesServicio.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnOrdenesServicio.ForeColor = Color.White;
            btnOrdenesServicio.Image = Properties.Resources.assignment;
            btnOrdenesServicio.Location = new Point(539, 183);
            btnOrdenesServicio.Margin = new Padding(3, 5, 3, 5);
            btnOrdenesServicio.Name = "btnOrdenesServicio";
            btnOrdenesServicio.Padding = new Padding(3, 0, 3, 8);
            btnOrdenesServicio.Size = new Size(150, 115);
            btnOrdenesServicio.TabIndex = 6;
            btnOrdenesServicio.Text = "&Gestión Ordenes Servicio";
            btnOrdenesServicio.TextAlign = ContentAlignment.BottomCenter;
            btnOrdenesServicio.UseVisualStyleBackColor = false;
            btnOrdenesServicio.Click += btnOrdenesServicio_Click;
            // 
            // btnConsultaOrdenes
            // 
            btnConsultaOrdenes.BackColor = Color.FromArgb(36, 50, 71);
            btnConsultaOrdenes.Cursor = Cursors.Hand;
            btnConsultaOrdenes.FlatStyle = FlatStyle.Flat;
            btnConsultaOrdenes.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnConsultaOrdenes.ForeColor = Color.White;
            btnConsultaOrdenes.Image = Properties.Resources.search;
            btnConsultaOrdenes.Location = new Point(369, 318);
            btnConsultaOrdenes.Margin = new Padding(3, 5, 3, 5);
            btnConsultaOrdenes.Name = "btnConsultaOrdenes";
            btnConsultaOrdenes.Padding = new Padding(3, 0, 3, 8);
            btnConsultaOrdenes.Size = new Size(150, 115);
            btnConsultaOrdenes.TabIndex = 7;
            btnConsultaOrdenes.Text = "&Consultar ordenes";
            btnConsultaOrdenes.TextAlign = ContentAlignment.BottomCenter;
            btnConsultaOrdenes.UseVisualStyleBackColor = false;
            btnConsultaOrdenes.Click += btnConsultaOrdenes_Click;
            // 
            // btnAgendaServicios
            // 
            btnAgendaServicios.BackColor = Color.FromArgb(36, 50, 71);
            btnAgendaServicios.Cursor = Cursors.Hand;
            btnAgendaServicios.FlatStyle = FlatStyle.Flat;
            btnAgendaServicios.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnAgendaServicios.ForeColor = Color.White;
            btnAgendaServicios.Image = Properties.Resources.calendar;
            btnAgendaServicios.Location = new Point(369, 48);
            btnAgendaServicios.Margin = new Padding(3, 5, 3, 5);
            btnAgendaServicios.Name = "btnAgendaServicios";
            btnAgendaServicios.Padding = new Padding(3, 0, 3, 8);
            btnAgendaServicios.Size = new Size(150, 115);
            btnAgendaServicios.TabIndex = 8;
            btnAgendaServicios.Text = "&Agenda de servicios";
            btnAgendaServicios.TextAlign = ContentAlignment.BottomCenter;
            btnAgendaServicios.UseVisualStyleBackColor = false;
            btnAgendaServicios.Click += btnAgendaServicios_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(36, 50, 71);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Image = Properties.Resources.dashboard;
            btnDashboard.Location = new Point(199, 183);
            btnDashboard.Margin = new Padding(3, 5, 3, 5);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(3, 0, 3, 8);
            btnDashboard.Size = new Size(150, 115);
            btnDashboard.TabIndex = 9;
            btnDashboard.Text = "&Panel principal";
            btnDashboard.TextAlign = ContentAlignment.BottomCenter;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.BackColor = Color.FromArgb(36, 50, 71);
            btnConfiguracion.Cursor = Cursors.Hand;
            btnConfiguracion.FlatStyle = FlatStyle.Flat;
            btnConfiguracion.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnConfiguracion.ForeColor = Color.White;
            btnConfiguracion.Image = Properties.Resources.settings;
            btnConfiguracion.Location = new Point(539, 318);
            btnConfiguracion.Margin = new Padding(3, 5, 3, 5);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Padding = new Padding(3, 0, 3, 8);
            btnConfiguracion.Size = new Size(150, 115);
            btnConfiguracion.TabIndex = 10;
            btnConfiguracion.Text = "&Configuración";
            btnConfiguracion.TextAlign = ContentAlignment.BottomCenter;
            btnConfiguracion.UseVisualStyleBackColor = false;
            btnConfiguracion.Click += btnConfiguracion_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 10);
            label1.Name = "label1";
            label1.Size = new Size(0, 19);
            label1.TabIndex = 11;
            label1.Click += label1_Click;
            // 
            // btnImportarRefacciones
            // 
            btnImportarRefacciones.BackColor = Color.FromArgb(36, 50, 71);
            btnImportarRefacciones.Cursor = Cursors.Hand;
            btnImportarRefacciones.FlatStyle = FlatStyle.Flat;
            btnImportarRefacciones.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            btnImportarRefacciones.ForeColor = Color.White;
            btnImportarRefacciones.Image = Properties.Resources.upload_file;
            btnImportarRefacciones.Location = new Point(29, 318);
            btnImportarRefacciones.Margin = new Padding(3, 5, 3, 5);
            btnImportarRefacciones.Name = "btnImportarRefacciones";
            btnImportarRefacciones.Padding = new Padding(3, 0, 3, 8);
            btnImportarRefacciones.Size = new Size(150, 115);
            btnImportarRefacciones.TabIndex = 23;
            btnImportarRefacciones.Text = "&Importar refacciones";
            btnImportarRefacciones.TextAlign = ContentAlignment.BottomCenter;
            btnImportarRefacciones.UseVisualStyleBackColor = false;
            btnImportarRefacciones.Click += btnImportarRefacciones_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(724, 468);
            Controls.Add(btnImportarRefacciones);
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
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load_1;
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
        private Button btnImportarRefacciones;
    }
}
