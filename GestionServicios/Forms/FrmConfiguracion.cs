using System;
using System.Globalization;
using System.Windows.Forms;
using GestionServicios.Services.Configuration;

namespace GestionServicios.Forms
{
    public partial class FrmConfiguracion : Form
    {
        private readonly ConfiguracionService _configuracionService;
        private readonly IdiomaService _idiomaService;
        private readonly string _idioma;

        public FrmConfiguracion(
            ConfiguracionService configuracionService,
            IdiomaService idiomaService,
            string idioma)
        {
            InitializeComponent();

            _configuracionService = configuracionService;
            _idiomaService = idiomaService;
            _idioma = idioma;

            ConfigurarControles();
            CargarDatos();
            AplicarIdioma();
        }

        private string T(string clave)
        {
            return _idiomaService.ObtenerTexto(clave, _idioma);
        }

        private void ConfigurarControles()
        {
            cmbMoneda.Items.Clear();
            cmbMoneda.Items.AddRange(new object[]
            {
                "MXN", "USD", "EUR"
            });

            cmbIdioma.Items.Clear();
            cmbIdioma.Items.Add(new OpcionIdioma("Español", "es"));
            cmbIdioma.Items.Add(new OpcionIdioma("English", "en"));

            cmbIdioma.DisplayMember = "Nombre";
            cmbIdioma.ValueMember = "Codigo";
        }

        private void CargarDatos()
        {
            try
            {
                ConfiguracionNegocio config =
                    _configuracionService.CargarConfiguracion();

                txtNombreComercial.Text = config.NombreComercial;
                nudTasaImpuesto.Value = config.TasaImpuesto * 100;

                if (TimeSpan.TryParse(config.HoraApertura, out TimeSpan apertura))
                    dtpHoraApertura.Value = DateTime.Today.Add(apertura);

                if (TimeSpan.TryParse(config.HoraCierre, out TimeSpan cierre))
                    dtpHoraCierre.Value = DateTime.Today.Add(cierre);

                cmbMoneda.SelectedItem = config.Moneda;

                for (int i = 0; i < cmbIdioma.Items.Count; i++)
                {
                    if (cmbIdioma.Items[i] is OpcionIdioma opcion &&
                        opcion.Codigo == config.IdiomaPredeterminado)
                    {
                        cmbIdioma.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ConfiguracionErrorCargar"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AplicarIdioma()
        {
            Text = T("ConfiguracionTitulo");
            lblTitulo.Text = T("ConfiguracionTitulo");
            lblNombreComercial.Text = T("ConfiguracionNombreComercial");
            lblTasaImpuesto.Text = T("ConfiguracionTasaImpuesto");
            lblHoraApertura.Text = T("ConfiguracionHoraApertura");
            lblHoraCierre.Text = T("ConfiguracionHoraCierre");
            lblMoneda.Text = T("ConfiguracionMoneda");
            lblIdioma.Text = T("ConfiguracionIdioma");
            btnGuardar.Text = T("ConfiguracionGuardar");
            btnCancelar.Text = T("ConfiguracionCancelar");

            if (cmbIdioma.Items.Count == 2)
            {
                ((OpcionIdioma)cmbIdioma.Items[0]!).Nombre =
                    T("ConfiguracionIdiomaEspanol");

                ((OpcionIdioma)cmbIdioma.Items[1]!).Nombre =
                    T("ConfiguracionIdiomaIngles");

                cmbIdioma.Refresh();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreComercial.Text))
            {
                MessageBox.Show(
                    T("ConfiguracionValidarNombre"),
                    T("ConfiguracionValidacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombreComercial.Focus();
                return;
            }

            if (cmbMoneda.SelectedItem == null ||
                cmbIdioma.SelectedItem is not OpcionIdioma idiomaSeleccionado)
            {
                MessageBox.Show(
                    T("ConfiguracionValidarOpciones"),
                    T("ConfiguracionValidacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dtpHoraCierre.Value.TimeOfDay <=
                dtpHoraApertura.Value.TimeOfDay)
            {
                MessageBox.Show(
                    T("ConfiguracionValidarHorario"),
                    T("ConfiguracionValidacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ConfiguracionNegocio config = new ConfiguracionNegocio
            {
                NombreComercial = txtNombreComercial.Text.Trim(),
                TasaImpuesto = nudTasaImpuesto.Value / 100,
                HoraApertura = dtpHoraApertura.Value.ToString("HH:mm"),
                HoraCierre = dtpHoraCierre.Value.ToString("HH:mm"),
                Moneda = cmbMoneda.SelectedItem.ToString()!,
                IdiomaPredeterminado = idiomaSeleccionado.Codigo
            };

            try
            {
                _configuracionService.GuardarConfiguracion(config);

                MessageBox.Show(
                    T("ConfiguracionGuardado"),
                    T("Exito"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ConfiguracionErrorGuardar"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private class OpcionIdioma
        {
            public string Nombre { get; set; }
            public string Codigo { get; }

            public OpcionIdioma(string nombre, string codigo)
            {
                Nombre = nombre;
                Codigo = codigo;
            }

            public override string ToString() => Nombre;
        }
    }
}