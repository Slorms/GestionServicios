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
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(36, 50, 71);
            btnClientes.Cursor = Cursors.Hand;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.ForeColor = Color.White;
            btnClientes.Location = new Point(30, 30);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(200, 50);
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
            btnEquipos.ForeColor = Color.White;
            btnEquipos.Location = new Point(255, 30);
            btnEquipos.Name = "btnEquipos";
            btnEquipos.Size = new Size(200, 50);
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
            btnTecnicos.ForeColor = Color.White;
            btnTecnicos.Location = new Point(488, 30);
            btnTecnicos.Name = "btnTecnicos";
            btnTecnicos.Size = new Size(200, 50);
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
            btnServicios.ForeColor = Color.White;
            btnServicios.Location = new Point(30, 114);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(200, 50);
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
            btnRefacciones.ForeColor = Color.White;
            btnRefacciones.Location = new Point(255, 114);
            btnRefacciones.Name = "btnRefacciones";
            btnRefacciones.Size = new Size(200, 50);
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
            btnMovimientosInventario.ForeColor = Color.White;
            btnMovimientosInventario.Location = new Point(488, 114);
            btnMovimientosInventario.Name = "btnMovimientosInventario";
            btnMovimientosInventario.Size = new Size(200, 50);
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
            btnOrdenesServicio.ForeColor = Color.White;
            btnOrdenesServicio.Location = new Point(30, 200);
            btnOrdenesServicio.Name = "btnOrdenesServicio";
            btnOrdenesServicio.Size = new Size(200, 50);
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
            btnConsultaOrdenes.ForeColor = Color.White;
            btnConsultaOrdenes.Location = new Point(255, 200);
            btnConsultaOrdenes.Name = "btnConsultaOrdenes";
            btnConsultaOrdenes.Size = new Size(200, 50);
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
            btnAgendaServicios.ForeColor = Color.White;
            btnAgendaServicios.Location = new Point(488, 200);
            btnAgendaServicios.Name = "btnAgendaServicios";
            btnAgendaServicios.Size = new Size(200, 50);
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
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(30, 275);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(200, 50);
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
            btnConfiguracion.ForeColor = Color.White;
            btnConfiguracion.Location = new Point(255, 275);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(200, 50);
            btnConfiguracion.TabIndex = 10;
            btnConfiguracion.Text = "⚙ Configuración";
            btnConfiguracion.UseVisualStyleBackColor = false;
            btnConfiguracion.Click += btnConfiguracion_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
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
    }
}
