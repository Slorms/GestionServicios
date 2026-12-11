namespace GestionServicios.Forms
{
    partial class FrmAgendaServicios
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
            pnlNavegacion = new Panel();
            cmbTecnico = new ComboBox();
            lblTecnicoFiltro = new Label();
            btnHoy = new Button();
            btnSemanaSiguiente = new Button();
            lblSemana = new Label();
            btnSemanaAnterior = new Button();
            dgvAgenda = new DataGridView();
            pnlLeyenda = new Panel();
            lblCancelada = new Label();
            lblFinalizada = new Label();
            lblEnProceso = new Label();
            lblPendiente = new Label();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            pnlNavegacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).BeginInit();
            pnlLeyenda.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(32, 54, 87);
            pnlEncabezado.Controls.Add(btnCerrar);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1184, 85);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.Gainsboro;
            lblSubtitulo.Location = new Point(27, 52);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(270, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Programación y seguimiento semanal de técnicos";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(244, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Agenda de servicios";
            // 
            // pnlNavegacion
            // 
            pnlNavegacion.BackColor = Color.White;
            pnlNavegacion.BorderStyle = BorderStyle.FixedSingle;
            pnlNavegacion.Controls.Add(cmbTecnico);
            pnlNavegacion.Controls.Add(lblTecnicoFiltro);
            pnlNavegacion.Controls.Add(btnHoy);
            pnlNavegacion.Controls.Add(btnSemanaSiguiente);
            pnlNavegacion.Controls.Add(lblSemana);
            pnlNavegacion.Controls.Add(btnSemanaAnterior);
            pnlNavegacion.Location = new Point(20, 105);
            pnlNavegacion.Name = "pnlNavegacion";
            pnlNavegacion.Size = new Size(1144, 65);
            pnlNavegacion.TabIndex = 1;
            // 
            // cmbTecnico
            // 
            cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTecnico.FormattingEnabled = true;
            cmbTecnico.Location = new Point(770, 14);
            cmbTecnico.Name = "cmbTecnico";
            cmbTecnico.Size = new Size(220, 23);
            cmbTecnico.TabIndex = 5;
            cmbTecnico.SelectedIndexChanged += cmbTecnico_SelectedIndexChanged;
            // 
            // lblTecnicoFiltro
            // 
            lblTecnicoFiltro.AutoSize = true;
            lblTecnicoFiltro.Location = new Point(700, 17);
            lblTecnicoFiltro.Name = "lblTecnicoFiltro";
            lblTecnicoFiltro.Size = new Size(51, 15);
            lblTecnicoFiltro.TabIndex = 4;
            lblTecnicoFiltro.Text = "Técnico:";
            // 
            // btnHoy
            // 
            btnHoy.FlatStyle = FlatStyle.Flat;
            btnHoy.Location = new Point(390, 15);
            btnHoy.Name = "btnHoy";
            btnHoy.Size = new Size(85, 32);
            btnHoy.TabIndex = 3;
            btnHoy.Text = "Hoy";
            btnHoy.UseVisualStyleBackColor = true;
            btnHoy.Click += btnHoy_Click;
            // 
            // btnSemanaSiguiente
            // 
            btnSemanaSiguiente.BackColor = Color.FromArgb(230, 234, 239);
            btnSemanaSiguiente.FlatStyle = FlatStyle.Flat;
            btnSemanaSiguiente.Location = new Point(320, 15);
            btnSemanaSiguiente.Name = "btnSemanaSiguiente";
            btnSemanaSiguiente.Size = new Size(40, 32);
            btnSemanaSiguiente.TabIndex = 2;
            btnSemanaSiguiente.Text = "▶";
            btnSemanaSiguiente.UseVisualStyleBackColor = false;
            btnSemanaSiguiente.Click += btnSemanaSiguiente_Click;
            // 
            // lblSemana
            // 
            lblSemana.AutoSize = true;
            lblSemana.Location = new Point(75, 17);
            lblSemana.Name = "lblSemana";
            lblSemana.Size = new Size(84, 15);
            lblSemana.TabIndex = 1;
            lblSemana.Text = "Semana actual";
            // 
            // btnSemanaAnterior
            // 
            btnSemanaAnterior.BackColor = Color.FromArgb(230, 234, 239);
            btnSemanaAnterior.FlatStyle = FlatStyle.Flat;
            btnSemanaAnterior.Location = new Point(15, 15);
            btnSemanaAnterior.Name = "btnSemanaAnterior";
            btnSemanaAnterior.Size = new Size(40, 32);
            btnSemanaAnterior.TabIndex = 0;
            btnSemanaAnterior.Text = "◀";
            btnSemanaAnterior.UseVisualStyleBackColor = false;
            btnSemanaAnterior.Click += btnSemanaAnterior_Click;
            // 
            // dgvAgenda
            // 
            dgvAgenda.AllowUserToAddRows = false;
            dgvAgenda.AllowUserToDeleteRows = false;
            dgvAgenda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAgenda.BackgroundColor = Color.White;
            dgvAgenda.ColumnHeadersHeight = 45;
            dgvAgenda.Location = new Point(20, 185);
            dgvAgenda.MultiSelect = false;
            dgvAgenda.Name = "dgvAgenda";
            dgvAgenda.ReadOnly = true;
            dgvAgenda.RowHeadersVisible = false;
            dgvAgenda.RowTemplate.Height = 45;
            dgvAgenda.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvAgenda.Size = new Size(1144, 455);
            dgvAgenda.TabIndex = 0;
            dgvAgenda.CellDoubleClick += dgvAgenda_CellDoubleClick;
            // 
            // pnlLeyenda
            // 
            pnlLeyenda.BackColor = Color.White;
            pnlLeyenda.Controls.Add(lblCancelada);
            pnlLeyenda.Controls.Add(lblFinalizada);
            pnlLeyenda.Controls.Add(lblEnProceso);
            pnlLeyenda.Controls.Add(lblPendiente);
            pnlLeyenda.Location = new Point(20, 650);
            pnlLeyenda.Name = "pnlLeyenda";
            pnlLeyenda.Size = new Size(1144, 45);
            pnlLeyenda.TabIndex = 2;
            // 
            // lblCancelada
            // 
            lblCancelada.AutoSize = true;
            lblCancelada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCancelada.ForeColor = Color.Firebrick;
            lblCancelada.Location = new Point(530, 12);
            lblCancelada.Name = "lblCancelada";
            lblCancelada.Size = new Size(72, 15);
            lblCancelada.TabIndex = 8;
            lblCancelada.Text = "● Cancelada";
            // 
            // lblFinalizada
            // 
            lblFinalizada.AutoSize = true;
            lblFinalizada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFinalizada.ForeColor = Color.ForestGreen;
            lblFinalizada.Location = new Point(360, 12);
            lblFinalizada.Name = "lblFinalizada";
            lblFinalizada.Size = new Size(70, 15);
            lblFinalizada.TabIndex = 7;
            lblFinalizada.Text = "● Finalizada";
            // 
            // lblEnProceso
            // 
            lblEnProceso.AutoSize = true;
            lblEnProceso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEnProceso.ForeColor = Color.RoyalBlue;
            lblEnProceso.Location = new Point(190, 12);
            lblEnProceso.Name = "lblEnProceso";
            lblEnProceso.Size = new Size(77, 15);
            lblEnProceso.TabIndex = 6;
            lblEnProceso.Text = "● En proceso";
            // 
            // lblPendiente
            // 
            lblPendiente.AutoSize = true;
            lblPendiente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPendiente.ForeColor = Color.Goldenrod;
            lblPendiente.Location = new Point(20, 12);
            lblPendiente.Name = "lblPendiente";
            lblPendiente.Size = new Size(74, 15);
            lblPendiente.TabIndex = 5;
            lblPendiente.Text = "● Pendiente";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(52, 68, 90);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(1054, 29);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 38);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmAgendaServicios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1184, 711);
            Controls.Add(pnlLeyenda);
            Controls.Add(dgvAgenda);
            Controls.Add(pnlNavegacion);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAgendaServicios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agenda de servicios";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlNavegacion.ResumeLayout(false);
            pnlNavegacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).EndInit();
            pnlLeyenda.ResumeLayout(false);
            pnlLeyenda.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private Panel pnlNavegacion;
        private ComboBox cmbTecnico;
        private Label lblTecnicoFiltro;
        private Button btnHoy;
        private Button btnSemanaSiguiente;
        private Label lblSemana;
        private Button btnSemanaAnterior;
        private DataGridView dgvAgenda;
        private Panel pnlLeyenda;
        private Label lblCancelada;
        private Label lblFinalizada;
        private Label lblEnProceso;
        private Label lblPendiente;
        private Button btnCerrar;
    }
}