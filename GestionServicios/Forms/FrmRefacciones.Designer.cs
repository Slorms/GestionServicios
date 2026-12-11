namespace GestionServicios.Forms
{
    partial class FrmRefacciones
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
            lblCodigo = new Label();
            grpDatosRefaccion = new GroupBox();
            btnLimpiar = new Button();
            btnDesactivar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            nudStock = new NumericUpDown();
            lblStock = new Label();
            txtPrecio = new TextBox();
            lblPrecio = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtCodigo = new TextBox();
            lblListaRefacciones = new Label();
            dgvRefacciones = new DataGridView();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            grpDatosRefaccion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRefacciones).BeginInit();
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
            lblSubtitulo.Size = new Size(299, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Administración del inventario de piezas y componentes";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(273, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de refacciones";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(30, 103);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(45, 15);
            lblBuscar.TabIndex = 1;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(155, 100);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(720, 23);
            txtBuscar.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(890, 98);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(150, 35);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "&Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(20, 35);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(49, 15);
            lblCodigo.TabIndex = 4;
            lblCodigo.Text = "Código:";
            // 
            // grpDatosRefaccion
            // 
            grpDatosRefaccion.Controls.Add(btnLimpiar);
            grpDatosRefaccion.Controls.Add(btnDesactivar);
            grpDatosRefaccion.Controls.Add(btnActualizar);
            grpDatosRefaccion.Controls.Add(btnGuardar);
            grpDatosRefaccion.Controls.Add(txtDescripcion);
            grpDatosRefaccion.Controls.Add(lblDescripcion);
            grpDatosRefaccion.Controls.Add(nudStock);
            grpDatosRefaccion.Controls.Add(lblStock);
            grpDatosRefaccion.Controls.Add(txtPrecio);
            grpDatosRefaccion.Controls.Add(lblPrecio);
            grpDatosRefaccion.Controls.Add(txtNombre);
            grpDatosRefaccion.Controls.Add(lblNombre);
            grpDatosRefaccion.Controls.Add(txtCodigo);
            grpDatosRefaccion.Controls.Add(lblCodigo);
            grpDatosRefaccion.Location = new Point(30, 145);
            grpDatosRefaccion.Name = "grpDatosRefaccion";
            grpDatosRefaccion.Size = new Size(1020, 270);
            grpDatosRefaccion.TabIndex = 5;
            grpDatosRefaccion.TabStop = false;
            grpDatosRefaccion.Text = "Datos de la refacción";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(490, 205);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 35);
            btnLimpiar.TabIndex = 17;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.BackColor = Color.FromArgb(192, 57, 43);
            btnDesactivar.Cursor = Cursors.Hand;
            btnDesactivar.FlatStyle = FlatStyle.Flat;
            btnDesactivar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDesactivar.ForeColor = Color.White;
            btnDesactivar.Location = new Point(370, 205);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(110, 35);
            btnDesactivar.TabIndex = 16;
            btnDesactivar.Text = "&Desactivar";
            btnDesactivar.UseVisualStyleBackColor = false;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(52, 152, 219);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(250, 205);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 35);
            btnActualizar.TabIndex = 15;
            btnActualizar.Text = "&Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(130, 205);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 35);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(130, 122);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(850, 55);
            txtDescripcion.TabIndex = 13;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(20, 125);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 12;
            lblDescripcion.Text = "Descripción:";
            // 
            // nudStock
            // 
            nudStock.Location = new Point(630, 77);
            nudStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(350, 23);
            nudStock.TabIndex = 11;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(520, 80);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(66, 15);
            lblStock.TabIndex = 10;
            lblStock.Text = "Existencias:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(130, 77);
            txtPrecio.MaxLength = 15;
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(350, 23);
            txtPrecio.TabIndex = 9;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(20, 80);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(43, 15);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Precio:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(630, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(350, 23);
            txtNombre.TabIndex = 7;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(520, 35);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(130, 32);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(350, 23);
            txtCodigo.TabIndex = 5;
            // 
            // lblListaRefacciones
            // 
            lblListaRefacciones.AutoSize = true;
            lblListaRefacciones.Location = new Point(30, 430);
            lblListaRefacciones.Name = "lblListaRefacciones";
            lblListaRefacciones.Size = new Size(139, 15);
            lblListaRefacciones.TabIndex = 13;
            lblListaRefacciones.Text = "Inventario de refacciones";
            // 
            // dgvRefacciones
            // 
            dgvRefacciones.AllowUserToAddRows = false;
            dgvRefacciones.AllowUserToDeleteRows = false;
            dgvRefacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRefacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRefacciones.Location = new Point(30, 465);
            dgvRefacciones.MultiSelect = false;
            dgvRefacciones.Name = "dgvRefacciones";
            dgvRefacciones.ReadOnly = true;
            dgvRefacciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRefacciones.Size = new Size(1020, 220);
            dgvRefacciones.TabIndex = 14;
            dgvRefacciones.CellClick += dgvRefacciones_CellClick;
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
            btnCerrar.TabIndex = 15;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmRefacciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1084, 701);
            Controls.Add(dgvRefacciones);
            Controls.Add(lblListaRefacciones);
            Controls.Add(grpDatosRefaccion);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            Name = "FrmRefacciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventario de Refacciones";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpDatosRefaccion.ResumeLayout(false);
            grpDatosRefaccion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRefacciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Label lblCodigo;
        private GroupBox grpDatosRefaccion;
        private Button btnGuardar;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private NumericUpDown nudStock;
        private Label lblStock;
        private TextBox txtPrecio;
        private Label lblPrecio;
        private TextBox txtNombre;
        private Label lblNombre;
        private TextBox txtCodigo;
        private Button btnLimpiar;
        private Button btnDesactivar;
        private Button btnActualizar;
        private Label lblListaRefacciones;
        private DataGridView dgvRefacciones;
        private Button btnCerrar;
    }
}