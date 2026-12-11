namespace GestionServicios.Forms
{
    partial class FrmImportarCSV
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
            btnSeleccionar = new Button();
            lblArchivo = new Label();
            btnAnalizar = new Button();
            lblVistaPrevia = new Label();
            dgvVistaPrevia = new DataGridView();
            lblErrores = new Label();
            lstErrores = new ListBox();
            btnImportar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(175, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Importación de refacciones CSV";
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(20, 65);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(150, 35);
            btnSeleccionar.TabIndex = 1;
            btnSeleccionar.Text = "Seleccionar CSV";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // lblArchivo
            // 
            lblArchivo.AutoSize = true;
            lblArchivo.Location = new Point(185, 73);
            lblArchivo.Name = "lblArchivo";
            lblArchivo.Size = new Size(161, 15);
            lblArchivo.TabIndex = 2;
            lblArchivo.Text = "Ningún archivo seleccionado";
            // 
            // btnAnalizar
            // 
            btnAnalizar.Enabled = false;
            btnAnalizar.Location = new Point(835, 65);
            btnAnalizar.Name = "btnAnalizar";
            btnAnalizar.Size = new Size(145, 35);
            btnAnalizar.TabIndex = 3;
            btnAnalizar.Text = "Analizar archivo";
            btnAnalizar.UseVisualStyleBackColor = true;
            btnAnalizar.Click += btnAnalizar_Click;
            // 
            // lblVistaPrevia
            // 
            lblVistaPrevia.AutoSize = true;
            lblVistaPrevia.Location = new Point(20, 120);
            lblVistaPrevia.Name = "lblVistaPrevia";
            lblVistaPrevia.Size = new Size(131, 15);
            lblVistaPrevia.TabIndex = 4;
            lblVistaPrevia.Text = "Vista previa de registros";
            // 
            // dgvVistaPrevia
            // 
            dgvVistaPrevia.AllowUserToAddRows = false;
            dgvVistaPrevia.AllowUserToDeleteRows = false;
            dgvVistaPrevia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVistaPrevia.Location = new Point(20, 150);
            dgvVistaPrevia.MultiSelect = false;
            dgvVistaPrevia.Name = "dgvVistaPrevia";
            dgvVistaPrevia.ReadOnly = true;
            dgvVistaPrevia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVistaPrevia.Size = new Size(960, 260);
            dgvVistaPrevia.TabIndex = 5;
            // 
            // lblErrores
            // 
            lblErrores.AutoSize = true;
            lblErrores.Location = new Point(20, 430);
            lblErrores.Name = "lblErrores";
            lblErrores.Size = new Size(127, 15);
            lblErrores.TabIndex = 6;
            lblErrores.Text = "Errores de importación";
            // 
            // lstErrores
            // 
            lstErrores.FormattingEnabled = true;
            lstErrores.HorizontalScrollbar = true;
            lstErrores.Location = new Point(20, 460);
            lstErrores.Name = "lstErrores";
            lstErrores.Size = new Size(960, 139);
            lstErrores.TabIndex = 7;
            // 
            // btnImportar
            // 
            btnImportar.Enabled = false;
            btnImportar.Location = new Point(610, 620);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(220, 35);
            btnImportar.TabIndex = 8;
            btnImportar.Text = "Importar a base de datos";
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += btnImportar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(845, 620);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(135, 35);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmImportarCSV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(btnCancelar);
            Controls.Add(btnImportar);
            Controls.Add(lstErrores);
            Controls.Add(lblErrores);
            Controls.Add(dgvVistaPrevia);
            Controls.Add(lblVistaPrevia);
            Controls.Add(btnAnalizar);
            Controls.Add(lblArchivo);
            Controls.Add(btnSeleccionar);
            Controls.Add(lblTitulo);
            Name = "FrmImportarCSV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Importación de refacciones";
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnSeleccionar;
        private Label lblArchivo;
        private Button btnAnalizar;
        private Label lblVistaPrevia;
        private DataGridView dgvVistaPrevia;
        private Label lblErrores;
        private ListBox lstErrores;
        private Button btnImportar;
        private Button btnCancelar;
    }
}