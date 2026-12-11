namespace GestionServicios.Forms
{
    partial class FrmTecnicos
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
            grpDatosTecnico = new GroupBox();
            btnLimpiar = new Button();
            btnDesactivar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            txtEspecialidad = new TextBox();
            lblEspecialidad = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblListaTecnicos = new Label();
            dgvTecnicos = new DataGridView();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            grpDatosTecnico.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTecnicos).BeginInit();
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
            lblSubtitulo.ForeColor = Color.FromArgb(210, 220, 235);
            lblSubtitulo.Location = new Point(27, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(197, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Administración del personal técnico";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(237, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de técnicos";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(30, 103);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(87, 15);
            lblBuscar.TabIndex = 1;
            lblBuscar.Text = "Buscar técnico:";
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
            // grpDatosTecnico
            // 
            grpDatosTecnico.Controls.Add(btnLimpiar);
            grpDatosTecnico.Controls.Add(btnDesactivar);
            grpDatosTecnico.Controls.Add(btnActualizar);
            grpDatosTecnico.Controls.Add(btnGuardar);
            grpDatosTecnico.Controls.Add(txtEspecialidad);
            grpDatosTecnico.Controls.Add(lblEspecialidad);
            grpDatosTecnico.Controls.Add(txtCorreo);
            grpDatosTecnico.Controls.Add(lblCorreo);
            grpDatosTecnico.Controls.Add(txtTelefono);
            grpDatosTecnico.Controls.Add(lblTelefono);
            grpDatosTecnico.Controls.Add(txtApellidos);
            grpDatosTecnico.Controls.Add(lblApellidos);
            grpDatosTecnico.Controls.Add(txtNombre);
            grpDatosTecnico.Controls.Add(lblNombre);
            grpDatosTecnico.Location = new Point(30, 145);
            grpDatosTecnico.Name = "grpDatosTecnico";
            grpDatosTecnico.Size = new Size(1020, 220);
            grpDatosTecnico.TabIndex = 4;
            grpDatosTecnico.TabStop = false;
            grpDatosTecnico.Text = "Datos del técnico";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(880, 120);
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
            btnDesactivar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDesactivar.ForeColor = Color.White;
            btnDesactivar.Location = new Point(760, 120);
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
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(640, 120);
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
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(520, 120);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 35);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.Location = new Point(130, 122);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.Size = new Size(350, 23);
            txtEspecialidad.TabIndex = 14;
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(20, 125);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(75, 15);
            lblEspecialidad.TabIndex = 13;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(630, 77);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(350, 23);
            txtCorreo.TabIndex = 12;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(520, 80);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(108, 15);
            lblCorreo.TabIndex = 11;
            lblCorreo.Text = "Correo electrónico:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(130, 77);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(350, 23);
            txtTelefono.TabIndex = 10;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(20, 80);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 9;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(630, 32);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(350, 23);
            txtApellidos.TabIndex = 8;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(520, 35);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(59, 15);
            lblApellidos.TabIndex = 7;
            lblApellidos.Text = "Apellidos:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(130, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(350, 23);
            txtNombre.TabIndex = 6;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 35);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre:";
            // 
            // lblListaTecnicos
            // 
            lblListaTecnicos.AutoSize = true;
            lblListaTecnicos.Location = new Point(30, 380);
            lblListaTecnicos.Name = "lblListaTecnicos";
            lblListaTecnicos.Size = new Size(155, 15);
            lblListaTecnicos.TabIndex = 10;
            lblListaTecnicos.Text = "Lista de técnicos registrados";
            // 
            // dgvTecnicos
            // 
            dgvTecnicos.AllowUserToAddRows = false;
            dgvTecnicos.AllowUserToDeleteRows = false;
            dgvTecnicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTecnicos.BackgroundColor = Color.White;
            dgvTecnicos.BorderStyle = BorderStyle.None;
            dgvTecnicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTecnicos.Location = new Point(30, 415);
            dgvTecnicos.MultiSelect = false;
            dgvTecnicos.Name = "dgvTecnicos";
            dgvTecnicos.ReadOnly = true;
            dgvTecnicos.RowHeadersVisible = false;
            dgvTecnicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTecnicos.Size = new Size(1020, 220);
            dgvTecnicos.TabIndex = 11;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(52, 68, 90);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(930, 25);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 38);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmTecnicos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1084, 661);
            Controls.Add(dgvTecnicos);
            Controls.Add(lblListaTecnicos);
            Controls.Add(grpDatosTecnico);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(pnlEncabezado);
            Name = "FrmTecnicos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de técnicos";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpDatosTecnico.ResumeLayout(false);
            grpDatosTecnico.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTecnicos).EndInit();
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
        private GroupBox grpDatosTecnico;
        private Label lblEspecialidad;
        private TextBox txtCorreo;
        private Label lblCorreo;
        private TextBox txtTelefono;
        private Label lblTelefono;
        private TextBox txtApellidos;
        private Label lblApellidos;
        private TextBox txtNombre;
        private Label lblNombre;
        private Button btnLimpiar;
        private Button btnDesactivar;
        private Button btnActualizar;
        private Button btnGuardar;
        private TextBox txtEspecialidad;
        private Label lblListaTecnicos;
        private DataGridView dgvTecnicos;
        private Button btnCerrar;
    }
}