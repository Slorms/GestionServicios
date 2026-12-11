namespace GestionServicios.Forms
{
    partial class FrmOrdenesServicio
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
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            grpDatosOrden = new GroupBox();
            cmbOrden = new ComboBox();
            cmbEstado = new ComboBox();
            lblOrden = new Label();
            lblEstado = new Label();
            dtpFechaFin = new DateTimePicker();
            lblFechaFin = new Label();
            dtpFechaInicio = new DateTimePicker();
            lblFechaInicio = new Label();
            cmbTecnico = new ComboBox();
            lblTecnico = new Label();
            cmbEquipo = new ComboBox();
            lblEquipo = new Label();
            cmbCliente = new ComboBox();
            lblCliente = new Label();
            grpDiagnostico = new GroupBox();
            txtDescripcionTrabajo = new TextBox();
            lblDescripcionTrabajo = new Label();
            txtDiagnostico = new TextBox();
            lblDiagnostico = new Label();
            grpDetallesOrden = new GroupBox();
            dgvDetalles = new DataGridView();
            btnAgregarDetalle = new Button();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            cmbConcepto = new ComboBox();
            lblConcepto = new Label();
            cmbTipoDetalle = new ComboBox();
            lblTipoDetalle = new Label();
            lblSubtotal = new Label();
            lblImpuesto = new Label();
            lblTotal = new Label();
            btnGuardar = new Button();
            btnActualizarEstado = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            grpDatosOrden.SuspendLayout();
            grpDiagnostico.SuspendLayout();
            grpDetallesOrden.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(23, 43, 77);
            pnlEncabezado.Controls.Add(btnCerrar);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1184, 85);
            pnlEncabezado.TabIndex = 1;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(27, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(324, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registro, seguimiento y administración de servicios técnicos";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(366, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de órdenes de servicio";
            // 
            // grpDatosOrden
            // 
            grpDatosOrden.Controls.Add(cmbOrden);
            grpDatosOrden.Controls.Add(cmbEstado);
            grpDatosOrden.Controls.Add(lblOrden);
            grpDatosOrden.Controls.Add(lblEstado);
            grpDatosOrden.Controls.Add(dtpFechaFin);
            grpDatosOrden.Controls.Add(lblFechaFin);
            grpDatosOrden.Controls.Add(dtpFechaInicio);
            grpDatosOrden.Controls.Add(lblFechaInicio);
            grpDatosOrden.Controls.Add(cmbTecnico);
            grpDatosOrden.Controls.Add(lblTecnico);
            grpDatosOrden.Controls.Add(cmbEquipo);
            grpDatosOrden.Controls.Add(lblEquipo);
            grpDatosOrden.Controls.Add(cmbCliente);
            grpDatosOrden.Controls.Add(lblCliente);
            grpDatosOrden.Location = new Point(25, 100);
            grpDatosOrden.Name = "grpDatosOrden";
            grpDatosOrden.Size = new Size(1130, 220);
            grpDatosOrden.TabIndex = 2;
            grpDatosOrden.TabStop = false;
            grpDatosOrden.Text = "Datos generales de la orden";
            // 
            // cmbOrden
            // 
            cmbOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrden.FormattingEnabled = true;
            cmbOrden.Location = new Point(660, 162);
            cmbOrden.Name = "cmbOrden";
            cmbOrden.Size = new Size(200, 23);
            cmbOrden.TabIndex = 21;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(660, 122);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(200, 23);
            cmbEstado.TabIndex = 11;
            // 
            // lblOrden
            // 
            lblOrden.AutoSize = true;
            lblOrden.Location = new Point(550, 165);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(105, 15);
            lblOrden.TabIndex = 12;
            lblOrden.Text = "Orden a actualizar:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(550, 125);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaFin.Format = DateTimePickerFormat.Custom;
            dtpFechaFin.Location = new Point(130, 122);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.ShowUpDown = true;
            dtpFechaFin.Size = new Size(200, 23);
            dtpFechaFin.TabIndex = 9;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(20, 125);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(58, 15);
            lblFechaFin.TabIndex = 8;
            lblFechaFin.Text = "Fecha fin:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaInicio.Format = DateTimePickerFormat.Custom;
            dtpFechaInicio.Location = new Point(660, 77);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.ShowUpDown = true;
            dtpFechaInicio.Size = new Size(200, 23);
            dtpFechaInicio.TabIndex = 7;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(550, 80);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(73, 15);
            lblFechaInicio.TabIndex = 6;
            lblFechaInicio.Text = "Fecha inicio:";
            // 
            // cmbTecnico
            // 
            cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTecnico.FormattingEnabled = true;
            cmbTecnico.Location = new Point(130, 77);
            cmbTecnico.Name = "cmbTecnico";
            cmbTecnico.Size = new Size(380, 23);
            cmbTecnico.TabIndex = 5;
            // 
            // lblTecnico
            // 
            lblTecnico.AutoSize = true;
            lblTecnico.Location = new Point(20, 80);
            lblTecnico.Name = "lblTecnico";
            lblTecnico.Size = new Size(51, 15);
            lblTecnico.TabIndex = 4;
            lblTecnico.Text = "Técnico:";
            // 
            // cmbEquipo
            // 
            cmbEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipo.FormattingEnabled = true;
            cmbEquipo.Location = new Point(660, 32);
            cmbEquipo.Name = "cmbEquipo";
            cmbEquipo.Size = new Size(430, 23);
            cmbEquipo.TabIndex = 3;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Location = new Point(550, 35);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(47, 15);
            lblEquipo.TabIndex = 2;
            lblEquipo.Text = "Equipo:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(130, 32);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(380, 23);
            cmbCliente.TabIndex = 1;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(20, 35);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(47, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // grpDiagnostico
            // 
            grpDiagnostico.Controls.Add(txtDescripcionTrabajo);
            grpDiagnostico.Controls.Add(lblDescripcionTrabajo);
            grpDiagnostico.Controls.Add(txtDiagnostico);
            grpDiagnostico.Controls.Add(lblDiagnostico);
            grpDiagnostico.Location = new Point(25, 330);
            grpDiagnostico.Name = "grpDiagnostico";
            grpDiagnostico.Size = new Size(1130, 145);
            grpDiagnostico.TabIndex = 3;
            grpDiagnostico.TabStop = false;
            grpDiagnostico.Text = "Diagnóstico y descripción del trabajo";
            // 
            // txtDescripcionTrabajo
            // 
            txtDescripcionTrabajo.Location = new Point(130, 82);
            txtDescripcionTrabajo.MaxLength = 1000;
            txtDescripcionTrabajo.Multiline = true;
            txtDescripcionTrabajo.Name = "txtDescripcionTrabajo";
            txtDescripcionTrabajo.ScrollBars = ScrollBars.Vertical;
            txtDescripcionTrabajo.Size = new Size(960, 40);
            txtDescripcionTrabajo.TabIndex = 12;
            // 
            // lblDescripcionTrabajo
            // 
            lblDescripcionTrabajo.AutoSize = true;
            lblDescripcionTrabajo.Location = new Point(20, 85);
            lblDescripcionTrabajo.Name = "lblDescripcionTrabajo";
            lblDescripcionTrabajo.Size = new Size(49, 15);
            lblDescripcionTrabajo.TabIndex = 11;
            lblDescripcionTrabajo.Text = "Trabajo:";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(130, 32);
            txtDiagnostico.MaxLength = 500;
            txtDiagnostico.Multiline = true;
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.ScrollBars = ScrollBars.Vertical;
            txtDiagnostico.Size = new Size(960, 40);
            txtDiagnostico.TabIndex = 10;
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.AutoSize = true;
            lblDiagnostico.Location = new Point(20, 35);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(73, 15);
            lblDiagnostico.TabIndex = 9;
            lblDiagnostico.Text = "Diagnóstico:";
            // 
            // grpDetallesOrden
            // 
            grpDetallesOrden.Controls.Add(dgvDetalles);
            grpDetallesOrden.Controls.Add(btnAgregarDetalle);
            grpDetallesOrden.Controls.Add(nudCantidad);
            grpDetallesOrden.Controls.Add(lblCantidad);
            grpDetallesOrden.Controls.Add(cmbConcepto);
            grpDetallesOrden.Controls.Add(lblConcepto);
            grpDetallesOrden.Controls.Add(cmbTipoDetalle);
            grpDetallesOrden.Controls.Add(lblTipoDetalle);
            grpDetallesOrden.Location = new Point(25, 485);
            grpDetallesOrden.Name = "grpDetallesOrden";
            grpDetallesOrden.Size = new Size(1130, 180);
            grpDetallesOrden.TabIndex = 4;
            grpDetallesOrden.TabStop = false;
            grpDetallesOrden.Text = "Servicios y refacciones";
            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Location = new Point(20, 75);
            dgvDetalles.MultiSelect = false;
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(1070, 90);
            dgvDetalles.TabIndex = 17;
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Location = new Point(970, 30);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(120, 35);
            btnAgregarDetalle.TabIndex = 16;
            btnAgregarDetalle.Text = "&Agregar";
            btnAgregarDetalle.UseVisualStyleBackColor = true;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(850, 32);
            nudCantidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(100, 23);
            nudCantidad.TabIndex = 15;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(770, 35);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 14;
            lblCantidad.Text = "Cantidad:";
            // 
            // cmbConcepto
            // 
            cmbConcepto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConcepto.FormattingEnabled = true;
            cmbConcepto.Location = new Point(400, 32);
            cmbConcepto.Name = "cmbConcepto";
            cmbConcepto.Size = new Size(350, 23);
            cmbConcepto.TabIndex = 13;
            // 
            // lblConcepto
            // 
            lblConcepto.AutoSize = true;
            lblConcepto.Location = new Point(300, 35);
            lblConcepto.Name = "lblConcepto";
            lblConcepto.Size = new Size(62, 15);
            lblConcepto.TabIndex = 12;
            lblConcepto.Text = "Concepto:";
            // 
            // cmbTipoDetalle
            // 
            cmbTipoDetalle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDetalle.FormattingEnabled = true;
            cmbTipoDetalle.Items.AddRange(new object[] { "Servicio", "Refacción" });
            cmbTipoDetalle.Location = new Point(100, 32);
            cmbTipoDetalle.Name = "cmbTipoDetalle";
            cmbTipoDetalle.Size = new Size(180, 23);
            cmbTipoDetalle.TabIndex = 11;
            // 
            // lblTipoDetalle
            // 
            lblTipoDetalle.AutoSize = true;
            lblTipoDetalle.Location = new Point(20, 35);
            lblTipoDetalle.Name = "lblTipoDetalle";
            lblTipoDetalle.Size = new Size(34, 15);
            lblTipoDetalle.TabIndex = 10;
            lblTipoDetalle.Text = "Tipo:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(30, 675);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(84, 15);
            lblSubtotal.TabIndex = 10;
            lblSubtotal.Text = "Subtotal: $0.00";
            // 
            // lblImpuesto
            // 
            lblImpuesto.AutoSize = true;
            lblImpuesto.Location = new Point(260, 675);
            lblImpuesto.Name = "lblImpuesto";
            lblImpuesto.Size = new Size(90, 15);
            lblImpuesto.TabIndex = 11;
            lblImpuesto.Text = "Impuesto: $0.00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(490, 675);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(66, 15);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "Total: $0.00";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(30, 720);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.TabIndex = 17;
            btnGuardar.Text = "&Guardar orden";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizarEstado
            // 
            btnActualizarEstado.Location = new Point(195, 720);
            btnActualizarEstado.Name = "btnActualizarEstado";
            btnActualizarEstado.Size = new Size(160, 40);
            btnActualizarEstado.TabIndex = 18;
            btnActualizarEstado.Text = "&Actualizar estado";
            btnActualizarEstado.UseVisualStyleBackColor = true;
            btnActualizarEstado.Click += btnActualizarEstado_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(370, 720);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 40);
            btnLimpiar.TabIndex = 20;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(52, 68, 90);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(1045, 25);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 38);
            btnCerrar.TabIndex = 21;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmOrdenesServicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1184, 811);
            Controls.Add(btnLimpiar);
            Controls.Add(btnActualizarEstado);
            Controls.Add(btnGuardar);
            Controls.Add(lblTotal);
            Controls.Add(lblImpuesto);
            Controls.Add(lblSubtotal);
            Controls.Add(grpDetallesOrden);
            Controls.Add(grpDiagnostico);
            Controls.Add(grpDatosOrden);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            Name = "FrmOrdenesServicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de órdenes de servicio";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpDatosOrden.ResumeLayout(false);
            grpDatosOrden.PerformLayout();
            grpDiagnostico.ResumeLayout(false);
            grpDiagnostico.PerformLayout();
            grpDetallesOrden.ResumeLayout(false);
            grpDetallesOrden.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private GroupBox grpDatosOrden;
        private Label lblCliente;
        private ComboBox cmbEstado;
        private Label lblEstado;
        private DateTimePicker dtpFechaFin;
        private Label lblFechaFin;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaInicio;
        private ComboBox cmbTecnico;
        private Label lblTecnico;
        private ComboBox cmbEquipo;
        private Label lblEquipo;
        private ComboBox cmbCliente;
        private GroupBox grpDiagnostico;
        private TextBox txtDescripcionTrabajo;
        private Label lblDescripcionTrabajo;
        private TextBox txtDiagnostico;
        private Label lblDiagnostico;
        private GroupBox grpDetallesOrden;
        private ComboBox cmbConcepto;
        private Label lblConcepto;
        private ComboBox cmbTipoDetalle;
        private Label lblTipoDetalle;
        private Button btnLimpiar;
        private DataGridView dgvDetalles;
        private Button btnAgregarDetalle;
        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private Label lblSubtotal;
        private Label lblImpuesto;
        private Label lblTotal;
        private Button btnGuardar;
        private Button btnActualizarEstado;
        private Label lblOrden;
        private ComboBox cmbOrden;
        private Button btnCerrar;
    }
}