using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Services.Configuration;
using GestionServicios.Services.ImportExport;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionServicios.Forms
{

    public partial class FrmImportarCSV : Form
    {
        private string rutaArchivo = string.Empty;
        private readonly CsvImportService _csvImportService = new();
        private readonly RefaccionRepository _refaccionRepository;
        private readonly ImportacionCsvRepository _importacionCsvRepository;
        private readonly IdiomaService _idiomaService = new();
        private string _idioma = "es";
        private ImportacionCsvResultado? _resultadoActual;
        public FrmImportarCSV()
        {
            InitializeComponent();
        }

        public FrmImportarCSV(DatabaseConnection databaseConnection, string idioma)
        {
            InitializeComponent();

            _refaccionRepository = new RefaccionRepository(databaseConnection);
            _importacionCsvRepository = new ImportacionCsvRepository(databaseConnection);

            _idioma = idioma;

            AplicarIdioma();
        }
        private string T(string clave)
        {
            return _idiomaService.ObtenerTexto(clave, _idioma);
        }

        private void AplicarIdioma()
        {
            Text = T("ImportacionTitulo");

            lblTitulo.Text = T("ImportacionTitulo");
            btnSeleccionar.Text = T("ImportacionSeleccionar");
            lblArchivo.Text = T("ImportacionArchivoNinguno");
            btnAnalizar.Text = T("ImportacionAnalizar");
            lblVistaPrevia.Text = T("ImportacionVistaPrevia");
            lblErrores.Text = T("ImportacionErrores");
            btnImportar.Text = T("ImportacionImportar");
            btnCancelar.Text = T("ImportacionCancelar");
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new OpenFileDialog();

            dialogo.Title = T("ImportacionTituloSeleccionar");
            dialogo.Filter = T("ImportacionFiltroCSV");
            dialogo.Multiselect = false;

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = dialogo.FileName;

                lblArchivo.Text = Path.GetFileName(rutaArchivo);

                _resultadoActual = null;

                btnAnalizar.Enabled = true;
                btnImportar.Enabled = false;

                dgvVistaPrevia.DataSource = null;
                lstErrores.Items.Clear();
            }
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                return;

            try
            {
                _resultadoActual =
                    _csvImportService.AnalizarArchivo(rutaArchivo, _idioma);

                dgvVistaPrevia.DataSource = null;
                dgvVistaPrevia.DataSource = _resultadoActual.RefaccionesValidas;

                dgvVistaPrevia.Columns["IdRefaccion"].Visible = false;
                dgvVistaPrevia.Columns["Activo"].Visible = false;

                lstErrores.Items.Clear();

                foreach (string error in _resultadoActual.Errores)
                {
                    lstErrores.Items.Add(error);
                }

                btnImportar.Enabled = _resultadoActual.FilasValidas > 0;

                MessageBox.Show(
                    string.Format(
                        T("ImportacionResultado"),
                        _resultadoActual.TotalFilas,
                        _resultadoActual.FilasValidas,
                        _resultadoActual.FilasConError),
                    T("ImportacionTituloResultado"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ImportacionErrorAnalizar"), ex.Message),
                    T("ImportacionTituloError"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void btnImportar_Click(object sender, EventArgs e)
        {
            if (dgvVistaPrevia.DataSource == null)
                return;

            try
            {
                if (_resultadoActual == null)
                    return;

                ImportacionCsvResultado resultado = _resultadoActual;

                if (resultado.RefaccionesValidas.Count == 0)
                {
                    MessageBox.Show(
                        T("ImportacionSinRegistros"),
                        T("ImportacionTituloError"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult confirmacion = MessageBox.Show(
                    string.Format(
                        T("ImportacionPregunta"),
                        resultado.RefaccionesValidas.Count),
                    T("ImportacionConfirmar"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion != DialogResult.Yes)
                    return;

                var resumen = _refaccionRepository.SincronizarImportacion(
                    resultado.RefaccionesValidas);
                    _importacionCsvRepository.RegistrarImportacion(
                    rutaArchivo,
                    resultado.TotalFilas,
                    resultado.FilasValidas,
                    resumen.Insertadas,
                    resumen.Actualizadas,
                    resultado.FilasConError,
                    resultado.Errores
                );

                MessageBox.Show(
                    string.Format(
                        T("ImportacionExitosa"),
                        resumen.Insertadas,
                        resumen.Actualizadas,
                        resultado.FilasConError),
                    T("ImportacionTituloExito"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                btnImportar.Enabled = false;
                btnAnalizar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ImportacionErrorGuardar"), ex.Message),
                    T("ImportacionTituloError"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
