namespace GestionServicios.Forms
{
    partial class FrmMovimientosInventario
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
            grpDatosMovimiento = new GroupBox();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            txtMotivo = new TextBox();
            lblMotivo = new Label();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            cmbTipoMovimiento = new ComboBox();
            lblTipoMovimiento = new Label();
            cmbRefaccion = new ComboBox();
            lblRefaccion = new Label();
            lblHistorial = new Label();
            dgvMovimientos = new DataGridView();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            grpDatosMovimiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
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
            pnlEncabezado.Size = new Size(1084, 85);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(27, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(275, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Control de entradas, salidas y ajustes de existencias";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(323, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Movimientos de inventario";
            // 
            // grpDatosMovimiento
            // 
            grpDatosMovimiento.Controls.Add(btnLimpiar);
            grpDatosMovimiento.Controls.Add(btnRegistrar);
            grpDatosMovimiento.Controls.Add(txtMotivo);
            grpDatosMovimiento.Controls.Add(lblMotivo);
            grpDatosMovimiento.Controls.Add(nudCantidad);
            grpDatosMovimiento.Controls.Add(lblCantidad);
            grpDatosMovimiento.Controls.Add(cmbTipoMovimiento);
            grpDatosMovimiento.Controls.Add(lblTipoMovimiento);
            grpDatosMovimiento.Controls.Add(cmbRefaccion);
            grpDatosMovimiento.Controls.Add(lblRefaccion);
            grpDatosMovimiento.Location = new Point(30, 110);
            grpDatosMovimiento.Name = "grpDatosMovimiento";
            grpDatosMovimiento.Size = new Size(1020, 245);
            grpDatosMovimiento.TabIndex = 1;
            grpDatosMovimiento.TabStop = false;
            grpDatosMovimiento.Text = "Registrar movimiento";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(320, 155);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 35);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(39, 174, 96);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(130, 155);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(170, 35);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "&Registrar movimiento";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(630, 82);
            txtMotivo.MaxLength = 250;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(350, 23);
            txtMotivo.TabIndex = 9;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(520, 85);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(48, 15);
            lblMotivo.TabIndex = 8;
            lblMotivo.Text = "Motivo:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(130, 82);
            nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(350, 23);
            nudCantidad.TabIndex = 7;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(20, 85);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad:";
            // 
            // cmbTipoMovimiento
            // 
            cmbTipoMovimiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoMovimiento.FormattingEnabled = true;
            cmbTipoMovimiento.Location = new Point(630, 32);
            cmbTipoMovimiento.Name = "cmbTipoMovimiento";
            cmbTipoMovimiento.Size = new Size(350, 23);
            cmbTipoMovimiento.TabIndex = 5;
            // 
            // lblTipoMovimiento
            // 
            lblTipoMovimiento.AutoSize = true;
            lblTipoMovimiento.Location = new Point(520, 35);
            lblTipoMovimiento.Name = "lblTipoMovimiento";
            lblTipoMovimiento.Size = new Size(34, 15);
            lblTipoMovimiento.TabIndex = 4;
            lblTipoMovimiento.Text = "Tipo:";
            // 
            // cmbRefaccion
            // 
            cmbRefaccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRefaccion.FormattingEnabled = true;
            cmbRefaccion.Location = new Point(130, 32);
            cmbRefaccion.Name = "cmbRefaccion";
            cmbRefaccion.Size = new Size(350, 23);
            cmbRefaccion.TabIndex = 3;
            // 
            // lblRefaccion
            // 
            lblRefaccion.AutoSize = true;
            lblRefaccion.Location = new Point(20, 35);
            lblRefaccion.Name = "lblRefaccion";
            lblRefaccion.Size = new Size(62, 15);
            lblRefaccion.TabIndex = 2;
            lblRefaccion.Text = "Refacción:";
            // 
            // lblHistorial
            // 
            lblHistorial.AutoSize = true;
            lblHistorial.Location = new Point(30, 375);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(140, 15);
            lblHistorial.TabIndex = 7;
            lblHistorial.Text = "Historial de movimientos";
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovimientos.BackgroundColor = Color.White;
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(30, 410);
            dgvMovimientos.MultiSelect = false;
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.Size = new Size(1020, 275);
            dgvMovimientos.TabIndex = 8;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(52, 68, 90);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(940, 25);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 38);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmMovimientosInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1084, 701);
            Controls.Add(dgvMovimientos);
            Controls.Add(lblHistorial);
            Controls.Add(grpDatosMovimiento);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            Name = "FrmMovimientosInventario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Movimientos de inventario";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpDatosMovimiento.ResumeLayout(false);
            grpDatosMovimiento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private GroupBox grpDatosMovimiento;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private TextBox txtMotivo;
        private Label lblMotivo;
        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private ComboBox cmbTipoMovimiento;
        private Label lblTipoMovimiento;
        private ComboBox cmbRefaccion;
        private Label lblRefaccion;
        private Label lblHistorial;
        private DataGridView dgvMovimientos;
        private Button btnCerrar;
    }
}