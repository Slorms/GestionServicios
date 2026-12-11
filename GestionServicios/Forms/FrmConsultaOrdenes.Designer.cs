namespace GestionServicios.Forms
{
    partial class FrmConsultaOrdenes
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
            pnlFiltros = new Panel();
            btnLimpiarFiltros = new Button();
            btnBuscar = new Button();
            dtpHasta = new DateTimePicker();
            lblFechaFin = new Label();
            dtpDesde = new DateTimePicker();
            lblFechaInicio = new Label();
            cmbEstadoFiltro = new ComboBox();
            lblEstadoFiltro = new Label();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            lblFiltros = new Label();
            dgvOrdenes = new DataGridView();
            btnVerDetalles = new Button();
            btnActualizarEstado = new Button();
            btnCerrar = new Button();
            btnExportarCSV = new Button();
            pnlEncabezado.SuspendLayout();
            pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(32, 54, 87);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(btnCerrar);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1084, 90);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.Gainsboro;
            lblSubtitulo.Location = new Point(27, 55);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(286, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Seguimiento y administración de órdenes registradas";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(379, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Consulta de órdenes de servicio";
            // 
            // pnlFiltros
            // 
            pnlFiltros.BackColor = Color.White;
            pnlFiltros.Controls.Add(btnLimpiarFiltros);
            pnlFiltros.Controls.Add(btnBuscar);
            pnlFiltros.Controls.Add(dtpHasta);
            pnlFiltros.Controls.Add(lblFechaFin);
            pnlFiltros.Controls.Add(dtpDesde);
            pnlFiltros.Controls.Add(lblFechaInicio);
            pnlFiltros.Controls.Add(cmbEstadoFiltro);
            pnlFiltros.Controls.Add(lblEstadoFiltro);
            pnlFiltros.Controls.Add(txtBuscar);
            pnlFiltros.Controls.Add(lblBuscar);
            pnlFiltros.Controls.Add(lblFiltros);
            pnlFiltros.Location = new Point(20, 110);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(1044, 145);
            pnlFiltros.TabIndex = 1;
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.BackColor = Color.FromArgb(230, 234, 239);
            btnLimpiarFiltros.Cursor = Cursors.Hand;
            btnLimpiarFiltros.FlatStyle = FlatStyle.Flat;
            btnLimpiarFiltros.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiarFiltros.ForeColor = Color.FromArgb(45, 55, 72);
            btnLimpiarFiltros.Location = new Point(835, 45);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(175, 32);
            btnLimpiarFiltros.TabIndex = 10;
            btnLimpiarFiltros.Text = "&Limpiar filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = false;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(32, 54, 87);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(680, 45);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(140, 32);
            btnBuscar.TabIndex = 9;
            btnBuscar.Text = "&Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(340, 92);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(180, 23);
            dtpHasta.TabIndex = 8;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(280, 95);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(40, 15);
            lblFechaFin.TabIndex = 7;
            lblFechaFin.Text = "Hasta:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(75, 92);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(180, 23);
            dtpDesde.TabIndex = 6;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(15, 95);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(42, 15);
            lblFechaInicio.TabIndex = 5;
            lblFechaInicio.Text = "Desde:";
            // 
            // cmbEstadoFiltro
            // 
            cmbEstadoFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoFiltro.FormattingEnabled = true;
            cmbEstadoFiltro.Location = new Point(465, 45);
            cmbEstadoFiltro.Name = "cmbEstadoFiltro";
            cmbEstadoFiltro.Size = new Size(180, 23);
            cmbEstadoFiltro.TabIndex = 4;
            // 
            // lblEstadoFiltro
            // 
            lblEstadoFiltro.AutoSize = true;
            lblEstadoFiltro.Location = new Point(400, 48);
            lblEstadoFiltro.Name = "lblEstadoFiltro";
            lblEstadoFiltro.Size = new Size(45, 15);
            lblEstadoFiltro.TabIndex = 3;
            lblEstadoFiltro.Text = "Estado:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(130, 45);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(240, 23);
            txtBuscar.TabIndex = 2;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(15, 48);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(91, 15);
            lblBuscar.TabIndex = 1;
            lblBuscar.Text = "Orden o cliente:";
            // 
            // lblFiltros
            // 
            lblFiltros.AutoSize = true;
            lblFiltros.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFiltros.Location = new Point(15, 10);
            lblFiltros.Name = "lblFiltros";
            lblFiltros.Size = new Size(146, 20);
            lblFiltros.TabIndex = 0;
            lblFiltros.Text = "Filtros de búsqueda";
            // 
            // dgvOrdenes
            // 
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AllowUserToDeleteRows = false;
            dgvOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.BackgroundColor = Color.White;
            dgvOrdenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrdenes.Location = new Point(20, 275);
            dgvOrdenes.MultiSelect = false;
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.RowHeadersVisible = false;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.Size = new Size(1044, 300);
            dgvOrdenes.TabIndex = 2;
            // 
            // btnVerDetalles
            // 
            btnVerDetalles.BackColor = Color.FromArgb(32, 54, 87);
            btnVerDetalles.Cursor = Cursors.Hand;
            btnVerDetalles.FlatStyle = FlatStyle.Flat;
            btnVerDetalles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerDetalles.ForeColor = Color.White;
            btnVerDetalles.Location = new Point(20, 590);
            btnVerDetalles.Name = "btnVerDetalles";
            btnVerDetalles.Size = new Size(150, 35);
            btnVerDetalles.TabIndex = 10;
            btnVerDetalles.Text = "&Ver detalles";
            btnVerDetalles.UseVisualStyleBackColor = false;
            btnVerDetalles.Click += btnVerDetalles_Click;
            // 
            // btnActualizarEstado
            // 
            btnActualizarEstado.BackColor = Color.FromArgb(32, 54, 87);
            btnActualizarEstado.Cursor = Cursors.Hand;
            btnActualizarEstado.FlatStyle = FlatStyle.Flat;
            btnActualizarEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizarEstado.ForeColor = Color.White;
            btnActualizarEstado.Location = new Point(185, 590);
            btnActualizarEstado.Name = "btnActualizarEstado";
            btnActualizarEstado.Size = new Size(170, 35);
            btnActualizarEstado.TabIndex = 11;
            btnActualizarEstado.Text = "&Actualizar estado";
            btnActualizarEstado.UseVisualStyleBackColor = false;
            btnActualizarEstado.Click += btnActualizarEstado_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(230, 234, 239);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrar.ForeColor = Color.FromArgb(45, 55, 72);
            btnCerrar.Location = new Point(914, 19);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(150, 35);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnExportarCSV
            // 
            btnExportarCSV.BackColor = Color.FromArgb(39, 120, 80);
            btnExportarCSV.Cursor = Cursors.Hand;
            btnExportarCSV.FlatStyle = FlatStyle.Flat;
            btnExportarCSV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportarCSV.ForeColor = Color.White;
            btnExportarCSV.Location = new Point(914, 590);
            btnExportarCSV.Name = "btnExportarCSV";
            btnExportarCSV.Size = new Size(150, 35);
            btnExportarCSV.TabIndex = 13;
            btnExportarCSV.Text = "Exportar CSV";
            btnExportarCSV.UseVisualStyleBackColor = false;
            btnExportarCSV.Click += btnExportarCSV_Click;
            // 
            // FrmConsultaOrdenes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1084, 661);
            Controls.Add(btnExportarCSV);
            Controls.Add(btnActualizarEstado);
            Controls.Add(btnVerDetalles);
            Controls.Add(dgvOrdenes);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            Name = "FrmConsultaOrdenes";
            Text = "Consulta de órdenes de servicio";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private Panel pnlFiltros;
        private Label lblFiltros;
        private Button btnLimpiarFiltros;
        private Button btnBuscar;
        private DateTimePicker dtpHasta;
        private Label lblFechaFin;
        private DateTimePicker dtpDesde;
        private Label lblFechaInicio;
        private ComboBox cmbEstadoFiltro;
        private Label lblEstadoFiltro;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private DataGridView dgvOrdenes;
        private Button btnVerDetalles;
        private Button btnActualizarEstado;
        private Button btnCerrar;
        private Button btnExportarCSV;
    }
}