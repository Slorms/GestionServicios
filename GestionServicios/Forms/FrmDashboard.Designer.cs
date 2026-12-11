namespace GestionServicios.Forms
{
    partial class FrmDashboard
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
            btnActualizarDashboard = new Button();
            label2 = new Label();
            label1 = new Label();
            pnlPendientes = new Panel();
            lblValorPendientes = new Label();
            lblTituloPendientes = new Label();
            pnlEnProceso = new Panel();
            lblValorProceso = new Label();
            lblTituloProceso = new Label();
            pnlFinalizadas = new Panel();
            lblValorFinalizadas = new Label();
            lblTituloFinalizadas = new Label();
            pnlCanceladas = new Panel();
            lblValorCanceladas = new Label();
            lblTituloCanceladas = new Label();
            pnlIngresos = new Panel();
            lblValorIngresosHoy = new Label();
            lblIngresosHoy = new Label();
            lblValorIngresosMes = new Label();
            lblIngresosMes = new Label();
            lblTituloIngresos = new Label();
            pnlProximasOrdenes = new Panel();
            lblSinProximasOrdenes = new Label();
            dgvProximasOrdenes = new DataGridView();
            lblTituloProximasOrdenes = new Label();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            pnlPendientes.SuspendLayout();
            pnlEnProceso.SuspendLayout();
            pnlFinalizadas.SuspendLayout();
            pnlCanceladas.SuspendLayout();
            pnlIngresos.SuspendLayout();
            pnlProximasOrdenes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProximasOrdenes).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(32, 54, 87);
            pnlEncabezado.Controls.Add(btnCerrar);
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1184, 90);
            pnlEncabezado.TabIndex = 0;
            // 
            // btnActualizarDashboard
            // 
            btnActualizarDashboard.BackColor = Color.FromArgb(52, 78, 112);
            btnActualizarDashboard.FlatStyle = FlatStyle.Flat;
            btnActualizarDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizarDashboard.ForeColor = Color.White;
            btnActualizarDashboard.Location = new Point(1000, 659);
            btnActualizarDashboard.Name = "btnActualizarDashboard";
            btnActualizarDashboard.Size = new Size(160, 40);
            btnActualizarDashboard.TabIndex = 2;
            btnActualizarDashboard.Text = "↻ Actualizar";
            btnActualizarDashboard.UseVisualStyleBackColor = false;
            btnActualizarDashboard.Click += btnActualizarDashboard_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Gainsboro;
            label2.Location = new Point(27, 52);
            label2.Name = "label2";
            label2.Size = new Size(260, 15);
            label2.TabIndex = 1;
            label2.Text = "Resumen general del Centro de Servicio Técnico";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(25, 12);
            label1.Name = "label1";
            label1.Size = new Size(184, 32);
            label1.TabIndex = 0;
            label1.Text = "Panel principal";
            // 
            // pnlPendientes
            // 
            pnlPendientes.BackColor = Color.White;
            pnlPendientes.Controls.Add(lblValorPendientes);
            pnlPendientes.Controls.Add(lblTituloPendientes);
            pnlPendientes.Location = new Point(20, 115);
            pnlPendientes.Name = "pnlPendientes";
            pnlPendientes.Size = new Size(260, 135);
            pnlPendientes.TabIndex = 1;
            // 
            // lblValorPendientes
            // 
            lblValorPendientes.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorPendientes.ForeColor = Color.Goldenrod;
            lblValorPendientes.Location = new Point(15, 48);
            lblValorPendientes.Name = "lblValorPendientes";
            lblValorPendientes.Size = new Size(230, 45);
            lblValorPendientes.TabIndex = 2;
            lblValorPendientes.Text = "00";
            lblValorPendientes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTituloPendientes
            // 
            lblTituloPendientes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloPendientes.ForeColor = Color.FromArgb(100, 116, 139);
            lblTituloPendientes.Location = new Point(15, 18);
            lblTituloPendientes.Name = "lblTituloPendientes";
            lblTituloPendientes.Size = new Size(230, 25);
            lblTituloPendientes.TabIndex = 1;
            lblTituloPendientes.Text = "ÓRDENES PENDIENTES";
            lblTituloPendientes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlEnProceso
            // 
            pnlEnProceso.BackColor = Color.White;
            pnlEnProceso.Controls.Add(lblValorProceso);
            pnlEnProceso.Controls.Add(lblTituloProceso);
            pnlEnProceso.Location = new Point(300, 115);
            pnlEnProceso.Name = "pnlEnProceso";
            pnlEnProceso.Size = new Size(260, 135);
            pnlEnProceso.TabIndex = 2;
            // 
            // lblValorProceso
            // 
            lblValorProceso.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorProceso.ForeColor = Color.RoyalBlue;
            lblValorProceso.Location = new Point(15, 48);
            lblValorProceso.Name = "lblValorProceso";
            lblValorProceso.Size = new Size(230, 45);
            lblValorProceso.TabIndex = 4;
            lblValorProceso.Text = "00";
            lblValorProceso.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTituloProceso
            // 
            lblTituloProceso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloProceso.ForeColor = Color.FromArgb(100, 116, 139);
            lblTituloProceso.Location = new Point(15, 18);
            lblTituloProceso.Name = "lblTituloProceso";
            lblTituloProceso.Size = new Size(230, 25);
            lblTituloProceso.TabIndex = 3;
            lblTituloProceso.Text = "EN PROCESO";
            lblTituloProceso.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFinalizadas
            // 
            pnlFinalizadas.BackColor = Color.White;
            pnlFinalizadas.Controls.Add(lblValorFinalizadas);
            pnlFinalizadas.Controls.Add(lblTituloFinalizadas);
            pnlFinalizadas.Location = new Point(580, 115);
            pnlFinalizadas.Name = "pnlFinalizadas";
            pnlFinalizadas.Size = new Size(260, 135);
            pnlFinalizadas.TabIndex = 3;
            // 
            // lblValorFinalizadas
            // 
            lblValorFinalizadas.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorFinalizadas.ForeColor = Color.ForestGreen;
            lblValorFinalizadas.Location = new Point(15, 48);
            lblValorFinalizadas.Name = "lblValorFinalizadas";
            lblValorFinalizadas.Size = new Size(230, 45);
            lblValorFinalizadas.TabIndex = 6;
            lblValorFinalizadas.Text = "00";
            lblValorFinalizadas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTituloFinalizadas
            // 
            lblTituloFinalizadas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloFinalizadas.ForeColor = Color.FromArgb(100, 116, 139);
            lblTituloFinalizadas.Location = new Point(15, 18);
            lblTituloFinalizadas.Name = "lblTituloFinalizadas";
            lblTituloFinalizadas.Size = new Size(230, 25);
            lblTituloFinalizadas.TabIndex = 5;
            lblTituloFinalizadas.Text = "FINALIZADAS";
            lblTituloFinalizadas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCanceladas
            // 
            pnlCanceladas.BackColor = Color.White;
            pnlCanceladas.Controls.Add(lblValorCanceladas);
            pnlCanceladas.Controls.Add(lblTituloCanceladas);
            pnlCanceladas.Location = new Point(860, 115);
            pnlCanceladas.Name = "pnlCanceladas";
            pnlCanceladas.Size = new Size(260, 135);
            pnlCanceladas.TabIndex = 2;
            // 
            // lblValorCanceladas
            // 
            lblValorCanceladas.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorCanceladas.ForeColor = Color.Firebrick;
            lblValorCanceladas.Location = new Point(15, 48);
            lblValorCanceladas.Name = "lblValorCanceladas";
            lblValorCanceladas.Size = new Size(230, 45);
            lblValorCanceladas.TabIndex = 8;
            lblValorCanceladas.Text = "00";
            lblValorCanceladas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTituloCanceladas
            // 
            lblTituloCanceladas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloCanceladas.ForeColor = Color.FromArgb(100, 116, 139);
            lblTituloCanceladas.Location = new Point(15, 18);
            lblTituloCanceladas.Name = "lblTituloCanceladas";
            lblTituloCanceladas.Size = new Size(230, 25);
            lblTituloCanceladas.TabIndex = 7;
            lblTituloCanceladas.Text = "CANCELADAS";
            lblTituloCanceladas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlIngresos
            // 
            pnlIngresos.BackColor = Color.White;
            pnlIngresos.Controls.Add(lblValorIngresosHoy);
            pnlIngresos.Controls.Add(lblIngresosHoy);
            pnlIngresos.Controls.Add(lblValorIngresosMes);
            pnlIngresos.Controls.Add(lblIngresosMes);
            pnlIngresos.Controls.Add(lblTituloIngresos);
            pnlIngresos.Location = new Point(20, 280);
            pnlIngresos.Name = "pnlIngresos";
            pnlIngresos.Size = new Size(500, 350);
            pnlIngresos.TabIndex = 4;
            // 
            // lblValorIngresosHoy
            // 
            lblValorIngresosHoy.AutoSize = true;
            lblValorIngresosHoy.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblValorIngresosHoy.ForeColor = Color.ForestGreen;
            lblValorIngresosHoy.Location = new Point(20, 230);
            lblValorIngresosHoy.Name = "lblValorIngresosHoy";
            lblValorIngresosHoy.Size = new Size(93, 40);
            lblValorIngresosHoy.TabIndex = 4;
            lblValorIngresosHoy.Text = "$0.00";
            // 
            // lblIngresosHoy
            // 
            lblIngresosHoy.AutoSize = true;
            lblIngresosHoy.Location = new Point(20, 200);
            lblIngresosHoy.Name = "lblIngresosHoy";
            lblIngresosHoy.Size = new Size(90, 15);
            lblIngresosHoy.TabIndex = 3;
            lblIngresosHoy.Text = "Ingresos de hoy";
            // 
            // lblValorIngresosMes
            // 
            lblValorIngresosMes.AutoSize = true;
            lblValorIngresosMes.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblValorIngresosMes.ForeColor = Color.ForestGreen;
            lblValorIngresosMes.Location = new Point(20, 115);
            lblValorIngresosMes.Name = "lblValorIngresosMes";
            lblValorIngresosMes.Size = new Size(93, 40);
            lblValorIngresosMes.TabIndex = 2;
            lblValorIngresosMes.Text = "$0.00";
            // 
            // lblIngresosMes
            // 
            lblIngresosMes.AutoSize = true;
            lblIngresosMes.Location = new Point(20, 85);
            lblIngresosMes.Name = "lblIngresosMes";
            lblIngresosMes.Size = new Size(95, 15);
            lblIngresosMes.TabIndex = 1;
            lblIngresosMes.Text = "Ingresos del mes";
            // 
            // lblTituloIngresos
            // 
            lblTituloIngresos.AutoSize = true;
            lblTituloIngresos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloIngresos.Location = new Point(20, 18);
            lblTituloIngresos.Name = "lblTituloIngresos";
            lblTituloIngresos.Size = new Size(176, 20);
            lblTituloIngresos.TabIndex = 0;
            lblTituloIngresos.Text = "INGRESOS GENERADOS";
            // 
            // pnlProximasOrdenes
            // 
            pnlProximasOrdenes.BackColor = Color.White;
            pnlProximasOrdenes.Controls.Add(lblSinProximasOrdenes);
            pnlProximasOrdenes.Controls.Add(dgvProximasOrdenes);
            pnlProximasOrdenes.Controls.Add(lblTituloProximasOrdenes);
            pnlProximasOrdenes.Location = new Point(540, 280);
            pnlProximasOrdenes.Name = "pnlProximasOrdenes";
            pnlProximasOrdenes.Size = new Size(620, 350);
            pnlProximasOrdenes.TabIndex = 5;
            // 
            // lblSinProximasOrdenes
            // 
            lblSinProximasOrdenes.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSinProximasOrdenes.ForeColor = Color.FromArgb(120, 130, 145);
            lblSinProximasOrdenes.Location = new Point(120, 170);
            lblSinProximasOrdenes.Name = "lblSinProximasOrdenes";
            lblSinProximasOrdenes.Size = new Size(340, 30);
            lblSinProximasOrdenes.TabIndex = 7;
            lblSinProximasOrdenes.Text = "No hay órdenes próximas programadas.";
            lblSinProximasOrdenes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvProximasOrdenes
            // 
            dgvProximasOrdenes.AllowUserToAddRows = false;
            dgvProximasOrdenes.AllowUserToDeleteRows = false;
            dgvProximasOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProximasOrdenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProximasOrdenes.Location = new Point(15, 60);
            dgvProximasOrdenes.MultiSelect = false;
            dgvProximasOrdenes.Name = "dgvProximasOrdenes";
            dgvProximasOrdenes.ReadOnly = true;
            dgvProximasOrdenes.RowHeadersVisible = false;
            dgvProximasOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProximasOrdenes.Size = new Size(580, 270);
            dgvProximasOrdenes.TabIndex = 6;
            // 
            // lblTituloProximasOrdenes
            // 
            lblTituloProximasOrdenes.AutoSize = true;
            lblTituloProximasOrdenes.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloProximasOrdenes.Location = new Point(20, 18);
            lblTituloProximasOrdenes.Name = "lblTituloProximasOrdenes";
            lblTituloProximasOrdenes.Size = new Size(159, 20);
            lblTituloProximasOrdenes.TabIndex = 1;
            lblTituloProximasOrdenes.Text = "PRÓXIMAS ÓRDENES";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(52, 68, 90);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(1050, 29);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 38);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "&Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1184, 711);
            Controls.Add(pnlProximasOrdenes);
            Controls.Add(btnActualizarDashboard);
            Controls.Add(pnlIngresos);
            Controls.Add(pnlCanceladas);
            Controls.Add(pnlFinalizadas);
            Controls.Add(pnlEnProceso);
            Controls.Add(pnlPendientes);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            MinimumSize = new Size(1000, 650);
            Name = "FrmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panel principal - Centro de Servicio Técnico";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlPendientes.ResumeLayout(false);
            pnlEnProceso.ResumeLayout(false);
            pnlFinalizadas.ResumeLayout(false);
            pnlCanceladas.ResumeLayout(false);
            pnlIngresos.ResumeLayout(false);
            pnlIngresos.PerformLayout();
            pnlProximasOrdenes.ResumeLayout(false);
            pnlProximasOrdenes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProximasOrdenes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label label2;
        private Label label1;
        private Panel pnlPendientes;
        private Panel pnlEnProceso;
        private Panel pnlFinalizadas;
        private Panel pnlCanceladas;
        private Label lblValorPendientes;
        private Label lblTituloPendientes;
        private Label lblValorProceso;
        private Label lblTituloProceso;
        private Label lblValorFinalizadas;
        private Label lblTituloFinalizadas;
        private Label lblValorCanceladas;
        private Label lblTituloCanceladas;
        private Panel pnlIngresos;
        private Label lblValorIngresosHoy;
        private Label lblIngresosHoy;
        private Label lblValorIngresosMes;
        private Label lblIngresosMes;
        private Label lblTituloIngresos;
        private Panel pnlProximasOrdenes;
        private DataGridView dgvProximasOrdenes;
        private Label lblTituloProximasOrdenes;
        private Label lblSinProximasOrdenes;
        private Button btnActualizarDashboard;
        private Button btnCerrar;
    }
}