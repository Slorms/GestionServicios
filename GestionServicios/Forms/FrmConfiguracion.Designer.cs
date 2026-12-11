namespace GestionServicios.Forms
{
    partial class FrmConfiguracion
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
            lblTitulo = new Label();
            lblNombreComercial = new Label();
            txtNombreComercial = new TextBox();
            lblTasaImpuesto = new Label();
            nudTasaImpuesto = new NumericUpDown();
            lblHoraApertura = new Label();
            dtpHoraApertura = new DateTimePicker();
            lblHoraCierre = new Label();
            dtpHoraCierre = new DateTimePicker();
            lblMoneda = new Label();
            cmbMoneda = new ComboBox();
            lblIdioma = new Label();
            cmbIdioma = new ComboBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudTasaImpuesto).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(148, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Configuración del negocio";
            // 
            // lblNombreComercial
            // 
            lblNombreComercial.AutoSize = true;
            lblNombreComercial.Location = new Point(45, 95);
            lblNombreComercial.Name = "lblNombreComercial";
            lblNombreComercial.Size = new Size(109, 15);
            lblNombreComercial.TabIndex = 1;
            lblNombreComercial.Text = "Nombre comercial:";
            // 
            // txtNombreComercial
            // 
            txtNombreComercial.Location = new Point(240, 92);
            txtNombreComercial.Name = "txtNombreComercial";
            txtNombreComercial.Size = new Size(340, 23);
            txtNombreComercial.TabIndex = 2;
            // 
            // lblTasaImpuesto
            // 
            lblTasaImpuesto.AutoSize = true;
            lblTasaImpuesto.Location = new Point(45, 150);
            lblTasaImpuesto.Name = "lblTasaImpuesto";
            lblTasaImpuesto.Size = new Size(123, 15);
            lblTasaImpuesto.TabIndex = 3;
            lblTasaImpuesto.Text = "Tasa de impuesto (%):";
            // 
            // nudTasaImpuesto
            // 
            nudTasaImpuesto.DecimalPlaces = 2;
            nudTasaImpuesto.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudTasaImpuesto.Location = new Point(240, 147);
            nudTasaImpuesto.Name = "nudTasaImpuesto";
            nudTasaImpuesto.Size = new Size(150, 23);
            nudTasaImpuesto.TabIndex = 4;
            nudTasaImpuesto.Value = new decimal(new int[] { 16, 0, 0, 0 });
            // 
            // lblHoraApertura
            // 
            lblHoraApertura.AutoSize = true;
            lblHoraApertura.Location = new Point(45, 205);
            lblHoraApertura.Name = "lblHoraApertura";
            lblHoraApertura.Size = new Size(99, 15);
            lblHoraApertura.TabIndex = 5;
            lblHoraApertura.Text = "Hora de apertura:";
            // 
            // dtpHoraApertura
            // 
            dtpHoraApertura.Format = DateTimePickerFormat.Time;
            dtpHoraApertura.Location = new Point(240, 202);
            dtpHoraApertura.Name = "dtpHoraApertura";
            dtpHoraApertura.ShowUpDown = true;
            dtpHoraApertura.Size = new Size(150, 23);
            dtpHoraApertura.TabIndex = 6;
            // 
            // lblHoraCierre
            // 
            lblHoraCierre.AutoSize = true;
            lblHoraCierre.Location = new Point(45, 260);
            lblHoraCierre.Name = "lblHoraCierre";
            lblHoraCierre.Size = new Size(84, 15);
            lblHoraCierre.TabIndex = 7;
            lblHoraCierre.Text = "Hora de cierre:";
            // 
            // dtpHoraCierre
            // 
            dtpHoraCierre.Format = DateTimePickerFormat.Time;
            dtpHoraCierre.Location = new Point(240, 257);
            dtpHoraCierre.Name = "dtpHoraCierre";
            dtpHoraCierre.ShowUpDown = true;
            dtpHoraCierre.Size = new Size(150, 23);
            dtpHoraCierre.TabIndex = 8;
            // 
            // lblMoneda
            // 
            lblMoneda.AutoSize = true;
            lblMoneda.Location = new Point(45, 315);
            lblMoneda.Name = "lblMoneda";
            lblMoneda.Size = new Size(54, 15);
            lblMoneda.TabIndex = 9;
            lblMoneda.Text = "Moneda:";
            // 
            // cmbMoneda
            // 
            cmbMoneda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMoneda.FormattingEnabled = true;
            cmbMoneda.Location = new Point(240, 312);
            cmbMoneda.Name = "cmbMoneda";
            cmbMoneda.Size = new Size(200, 23);
            cmbMoneda.TabIndex = 10;
            // 
            // lblIdioma
            // 
            lblIdioma.AutoSize = true;
            lblIdioma.Location = new Point(45, 370);
            lblIdioma.Name = "lblIdioma";
            lblIdioma.Size = new Size(47, 15);
            lblIdioma.TabIndex = 11;
            lblIdioma.Text = "Idioma:";
            // 
            // cmbIdioma
            // 
            cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdioma.FormattingEnabled = true;
            cmbIdioma.Location = new Point(240, 367);
            cmbIdioma.Name = "cmbIdioma";
            cmbIdioma.Size = new Size(200, 23);
            cmbIdioma.TabIndex = 12;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(300, 450);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "&Guardar cambios";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(465, 450);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(120, 40);
            btnCancelar.TabIndex = 14;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmConfiguracion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(634, 511);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbIdioma);
            Controls.Add(lblIdioma);
            Controls.Add(cmbMoneda);
            Controls.Add(lblMoneda);
            Controls.Add(dtpHoraCierre);
            Controls.Add(lblHoraCierre);
            Controls.Add(dtpHoraApertura);
            Controls.Add(lblHoraApertura);
            Controls.Add(nudTasaImpuesto);
            Controls.Add(lblTasaImpuesto);
            Controls.Add(txtNombreComercial);
            Controls.Add(lblNombreComercial);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            Name = "FrmConfiguracion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración del negocio";
            ((System.ComponentModel.ISupportInitialize)nudTasaImpuesto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblNombreComercial;
        private TextBox txtNombreComercial;
        private Label lblTasaImpuesto;
        private NumericUpDown nudTasaImpuesto;
        private Label lblHoraApertura;
        private DateTimePicker dtpHoraApertura;
        private Label lblHoraCierre;
        private DateTimePicker dtpHoraCierre;
        private Label lblMoneda;
        private ComboBox cmbMoneda;
        private Label lblIdioma;
        private ComboBox cmbIdioma;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}