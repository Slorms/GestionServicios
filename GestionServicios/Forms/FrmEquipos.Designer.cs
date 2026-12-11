namespace GestionServicios.Forms
{
    partial class FrmEquipos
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
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            grpDatosEquipo = new GroupBox();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            txtNumeroSerie = new TextBox();
            lblNumeroSerie = new Label();
            txtModelo = new TextBox();
            lblModelo = new Label();
            txtMarca = new TextBox();
            lblMarca = new Label();
            cmbTipoEquipo = new ComboBox();
            lblTipoEquipo = new Label();
            cmbCliente = new ComboBox();
            lblCliente = new Label();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnDesactivar = new Button();
            btnLimpiar = new Button();
            lblListaEquipos = new Label();
            dgvEquipos = new DataGridView();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            grpDatosEquipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(36, 50, 71);
            pnlEncabezado.Controls.Add(btnCerrar);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1084, 100);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(32, 58);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(267, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Administra los equipos registrados de tus clientes";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(263, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de equipos";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(30, 120);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(85, 15);
            lblBuscar.TabIndex = 1;
            lblBuscar.Text = "Buscar equipo:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(155, 117);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(350, 23);
            txtBuscar.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(520, 116);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 32);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "&Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // grpDatosEquipo
            // 
            grpDatosEquipo.Controls.Add(txtDescripcion);
            grpDatosEquipo.Controls.Add(lblDescripcion);
            grpDatosEquipo.Controls.Add(txtNumeroSerie);
            grpDatosEquipo.Controls.Add(lblNumeroSerie);
            grpDatosEquipo.Controls.Add(txtModelo);
            grpDatosEquipo.Controls.Add(lblModelo);
            grpDatosEquipo.Controls.Add(txtMarca);
            grpDatosEquipo.Controls.Add(lblMarca);
            grpDatosEquipo.Controls.Add(cmbTipoEquipo);
            grpDatosEquipo.Controls.Add(lblTipoEquipo);
            grpDatosEquipo.Controls.Add(cmbCliente);
            grpDatosEquipo.Controls.Add(lblCliente);
            grpDatosEquipo.Location = new Point(30, 165);
            grpDatosEquipo.Name = "grpDatosEquipo";
            grpDatosEquipo.Size = new Size(1024, 210);
            grpDatosEquipo.TabIndex = 4;
            grpDatosEquipo.TabStop = false;
            grpDatosEquipo.Text = "Datos del equipo";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(640, 132);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(350, 23);
            txtDescripcion.TabIndex = 11;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(530, 135);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 10;
            lblDescripcion.Text = "Descripción:";
            // 
            // txtNumeroSerie
            // 
            txtNumeroSerie.Location = new Point(130, 132);
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.Size = new Size(350, 23);
            txtNumeroSerie.TabIndex = 9;
            // 
            // lblNumeroSerie
            // 
            lblNumeroSerie.AutoSize = true;
            lblNumeroSerie.Location = new Point(20, 135);
            lblNumeroSerie.Name = "lblNumeroSerie";
            lblNumeroSerie.Size = new Size(97, 15);
            lblNumeroSerie.TabIndex = 8;
            lblNumeroSerie.Text = "Número de serie:";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(640, 82);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(350, 23);
            txtModelo.TabIndex = 7;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(530, 85);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 6;
            lblModelo.Text = "Modelo:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(130, 82);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(350, 23);
            txtMarca.TabIndex = 5;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(20, 85);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 4;
            lblMarca.Text = "Marca:";
            // 
            // cmbTipoEquipo
            // 
            cmbTipoEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoEquipo.FormattingEnabled = true;
            cmbTipoEquipo.Location = new Point(640, 32);
            cmbTipoEquipo.Name = "cmbTipoEquipo";
            cmbTipoEquipo.Size = new Size(350, 23);
            cmbTipoEquipo.TabIndex = 3;
            // 
            // lblTipoEquipo
            // 
            lblTipoEquipo.AutoSize = true;
            lblTipoEquipo.Location = new Point(530, 35);
            lblTipoEquipo.Name = "lblTipoEquipo";
            lblTipoEquipo.Size = new Size(90, 15);
            lblTipoEquipo.TabIndex = 2;
            lblTipoEquipo.Text = "Tipo de equipo:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(130, 32);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(350, 23);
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
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(30, 390);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(140, 40);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(13, 110, 253);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(185, 390);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(140, 40);
            btnActualizar.TabIndex = 6;
            btnActualizar.Text = "&Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.BackColor = Color.FromArgb(220, 53, 69);
            btnDesactivar.Cursor = Cursors.Hand;
            btnDesactivar.FlatStyle = FlatStyle.Flat;
            btnDesactivar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDesactivar.ForeColor = Color.White;
            btnDesactivar.Location = new Point(340, 390);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(140, 40);
            btnDesactivar.TabIndex = 7;
            btnDesactivar.Text = "&Desactivar";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(495, 390);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 40);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblListaEquipos
            // 
            lblListaEquipos.AutoSize = true;
            lblListaEquipos.Location = new Point(30, 450);
            lblListaEquipos.Name = "lblListaEquipos";
            lblListaEquipos.Size = new Size(110, 15);
            lblListaEquipos.TabIndex = 12;
            lblListaEquipos.Text = "Equipos registrados";
            // 
            // dgvEquipos
            // 
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Location = new Point(30, 485);
            dgvEquipos.MultiSelect = false;
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.ReadOnly = true;
            dgvEquipos.RowHeadersVisible = false;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.Size = new Size(1024, 160);
            dgvEquipos.TabIndex = 13;
            dgvEquipos.CellClick += dgvEquipos_CellClick;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(52, 68, 90);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(944, 26);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 38);
            btnCerrar.TabIndex = 14;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1084, 661);
            Controls.Add(dgvEquipos);
            Controls.Add(lblListaEquipos);
            Controls.Add(btnLimpiar);
            Controls.Add(btnDesactivar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(grpDatosEquipo);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(pnlEncabezado);
            Name = "FrmEquipos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de equipos";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpDatosEquipo.ResumeLayout(false);
            grpDatosEquipo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private GroupBox grpDatosEquipo;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private TextBox txtNumeroSerie;
        private Label lblNumeroSerie;
        private TextBox txtModelo;
        private Label lblModelo;
        private TextBox txtMarca;
        private Label lblMarca;
        private ComboBox cmbTipoEquipo;
        private Label lblTipoEquipo;
        private ComboBox cmbCliente;
        private Label lblCliente;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnDesactivar;
        private Button btnLimpiar;
        private Label lblListaEquipos;
        private DataGridView dgvEquipos;
        private Button btnCerrar;
    }
}