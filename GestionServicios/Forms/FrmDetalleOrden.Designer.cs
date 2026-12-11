namespace GestionServicios.Forms
{
    partial class FrmDetalleOrden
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
            pnlInformacion = new Panel();
            lblEstado = new Label();
            lblEstadoTitulo = new Label();
            lblTecnico = new Label();
            lblTecnicoTitulo = new Label();
            lblEquipo = new Label();
            lblEquipoTitulo = new Label();
            lblCliente = new Label();
            lblClienteTitulo = new Label();
            lblNumeroOrden = new Label();
            lblNumeroTitulo = new Label();
            lblConceptos = new Label();
            dgvDetalles = new DataGridView();
            pnlTotales = new Panel();
            lblTotal = new Label();
            lblTotalTitulo = new Label();
            lblImpuesto = new Label();
            lblImpuestoTitulo = new Label();
            lblSubtotal = new Label();
            lblSubtotalTitulo = new Label();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            pnlInformacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            pnlTotales.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEncabezado.BackColor = Color.FromArgb(32, 54, 87);
            pnlEncabezado.Controls.Add(btnCerrar);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(884, 85);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.Gainsboro;
            lblSubtitulo.Location = new Point(27, 52);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(242, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Información general y conceptos registrados";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(335, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Detalle de orden de servicio";
            // 
            // pnlInformacion
            // 
            pnlInformacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlInformacion.BackColor = Color.White;
            pnlInformacion.BorderStyle = BorderStyle.FixedSingle;
            pnlInformacion.Controls.Add(lblEstado);
            pnlInformacion.Controls.Add(lblEstadoTitulo);
            pnlInformacion.Controls.Add(lblTecnico);
            pnlInformacion.Controls.Add(lblTecnicoTitulo);
            pnlInformacion.Controls.Add(lblEquipo);
            pnlInformacion.Controls.Add(lblEquipoTitulo);
            pnlInformacion.Controls.Add(lblCliente);
            pnlInformacion.Controls.Add(lblClienteTitulo);
            pnlInformacion.Controls.Add(lblNumeroOrden);
            pnlInformacion.Controls.Add(lblNumeroTitulo);
            pnlInformacion.Location = new Point(20, 105);
            pnlInformacion.Name = "pnlInformacion";
            pnlInformacion.Size = new Size(844, 145);
            pnlInformacion.TabIndex = 1;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(525, 85);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(0, 15);
            lblEstado.TabIndex = 9;
            // 
            // lblEstadoTitulo
            // 
            lblEstadoTitulo.AutoSize = true;
            lblEstadoTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstadoTitulo.Location = new Point(430, 85);
            lblEstadoTitulo.Name = "lblEstadoTitulo";
            lblEstadoTitulo.Size = new Size(46, 15);
            lblEstadoTitulo.TabIndex = 8;
            lblEstadoTitulo.Text = "Estado:";
            // 
            // lblTecnico
            // 
            lblTecnico.AutoSize = true;
            lblTecnico.Location = new Point(150, 85);
            lblTecnico.Name = "lblTecnico";
            lblTecnico.Size = new Size(0, 15);
            lblTecnico.TabIndex = 7;
            // 
            // lblTecnicoTitulo
            // 
            lblTecnicoTitulo.AutoSize = true;
            lblTecnicoTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTecnicoTitulo.Location = new Point(15, 85);
            lblTecnicoTitulo.Name = "lblTecnicoTitulo";
            lblTecnicoTitulo.Size = new Size(52, 15);
            lblTecnicoTitulo.TabIndex = 6;
            lblTecnicoTitulo.Text = "Técnico:";
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Location = new Point(525, 50);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(0, 15);
            lblEquipo.TabIndex = 5;
            // 
            // lblEquipoTitulo
            // 
            lblEquipoTitulo.AutoSize = true;
            lblEquipoTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEquipoTitulo.Location = new Point(430, 50);
            lblEquipoTitulo.Name = "lblEquipoTitulo";
            lblEquipoTitulo.Size = new Size(47, 15);
            lblEquipoTitulo.TabIndex = 4;
            lblEquipoTitulo.Text = "Equipo:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(150, 50);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(0, 15);
            lblCliente.TabIndex = 3;
            // 
            // lblClienteTitulo
            // 
            lblClienteTitulo.AutoSize = true;
            lblClienteTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblClienteTitulo.Location = new Point(15, 50);
            lblClienteTitulo.Name = "lblClienteTitulo";
            lblClienteTitulo.Size = new Size(49, 15);
            lblClienteTitulo.TabIndex = 2;
            lblClienteTitulo.Text = "Cliente:";
            // 
            // lblNumeroOrden
            // 
            lblNumeroOrden.AutoSize = true;
            lblNumeroOrden.Location = new Point(150, 15);
            lblNumeroOrden.Name = "lblNumeroOrden";
            lblNumeroOrden.Size = new Size(0, 15);
            lblNumeroOrden.TabIndex = 1;
            // 
            // lblNumeroTitulo
            // 
            lblNumeroTitulo.AutoSize = true;
            lblNumeroTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumeroTitulo.Location = new Point(15, 15);
            lblNumeroTitulo.Name = "lblNumeroTitulo";
            lblNumeroTitulo.Size = new Size(109, 15);
            lblNumeroTitulo.TabIndex = 0;
            lblNumeroTitulo.Text = "Número de orden:";
            // 
            // lblConceptos
            // 
            lblConceptos.AutoSize = true;
            lblConceptos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConceptos.Location = new Point(20, 265);
            lblConceptos.Name = "lblConceptos";
            lblConceptos.Size = new Size(166, 20);
            lblConceptos.TabIndex = 7;
            lblConceptos.Text = "Servicios y refacciones";
            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.BackgroundColor = Color.White;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Location = new Point(20, 295);
            dgvDetalles.MultiSelect = false;
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(844, 155);
            dgvDetalles.TabIndex = 8;
            // 
            // pnlTotales
            // 
            pnlTotales.BackColor = Color.White;
            pnlTotales.BorderStyle = BorderStyle.FixedSingle;
            pnlTotales.Controls.Add(lblTotal);
            pnlTotales.Controls.Add(lblTotalTitulo);
            pnlTotales.Controls.Add(lblImpuesto);
            pnlTotales.Controls.Add(lblImpuestoTitulo);
            pnlTotales.Controls.Add(lblSubtotal);
            pnlTotales.Controls.Add(lblSubtotalTitulo);
            pnlTotales.Location = new Point(20, 465);
            pnlTotales.Name = "pnlTotales";
            pnlTotales.Size = new Size(844, 75);
            pnlTotales.TabIndex = 9;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(455, 18);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(50, 21);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "$0.00";
            // 
            // lblTotalTitulo
            // 
            lblTotalTitulo.AutoSize = true;
            lblTotalTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalTitulo.Location = new Point(385, 20);
            lblTotalTitulo.Name = "lblTotalTitulo";
            lblTotalTitulo.Size = new Size(60, 21);
            lblTotalTitulo.TabIndex = 4;
            lblTotalTitulo.Text = "TOTAL:";
            // 
            // lblImpuesto
            // 
            lblImpuesto.AutoSize = true;
            lblImpuesto.Location = new Point(260, 22);
            lblImpuesto.Name = "lblImpuesto";
            lblImpuesto.Size = new Size(34, 15);
            lblImpuesto.TabIndex = 3;
            lblImpuesto.Text = "$0.00";
            // 
            // lblImpuestoTitulo
            // 
            lblImpuestoTitulo.AutoSize = true;
            lblImpuestoTitulo.Location = new Point(210, 22);
            lblImpuestoTitulo.Name = "lblImpuestoTitulo";
            lblImpuestoTitulo.Size = new Size(27, 15);
            lblImpuestoTitulo.TabIndex = 2;
            lblImpuestoTitulo.Text = "IVA:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(90, 22);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(34, 15);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "$0.00";
            // 
            // lblSubtotalTitulo
            // 
            lblSubtotalTitulo.AutoSize = true;
            lblSubtotalTitulo.Location = new Point(15, 22);
            lblSubtotalTitulo.Name = "lblSubtotalTitulo";
            lblSubtotalTitulo.Size = new Size(54, 15);
            lblSubtotalTitulo.TabIndex = 0;
            lblSubtotalTitulo.Text = "Subtotal:";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(230, 234, 239);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(45, 55, 72);
            btnCerrar.Location = new Point(719, 32);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(145, 35);
            btnCerrar.TabIndex = 10;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmDetalleOrden
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(884, 561);
            Controls.Add(pnlTotales);
            Controls.Add(dgvDetalles);
            Controls.Add(lblConceptos);
            Controls.Add(pnlInformacion);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDetalleOrden";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Detalle de orden de servicio";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlInformacion.ResumeLayout(false);
            pnlInformacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            pnlTotales.ResumeLayout(false);
            pnlTotales.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private Panel pnlInformacion;
        private Label lblEstado;
        private Label lblEstadoTitulo;
        private Label lblTecnico;
        private Label lblTecnicoTitulo;
        private Label lblEquipo;
        private Label lblEquipoTitulo;
        private Label lblCliente;
        private Label lblClienteTitulo;
        private Label lblNumeroOrden;
        private Label lblNumeroTitulo;
        private Label lblConceptos;
        private DataGridView dgvDetalles;
        private Panel pnlTotales;
        private Label lblTotal;
        private Label lblTotalTitulo;
        private Label lblImpuesto;
        private Label lblImpuestoTitulo;
        private Label lblSubtotal;
        private Label lblSubtotalTitulo;
        private Button btnCerrar;
    }
}