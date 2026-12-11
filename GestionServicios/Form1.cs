using GestionServicios.Forms;
using GestionServicios.Services.Configuration;
using System;
using System.IO;
using System.Windows.Forms;

namespace GestionServicios
{
    public partial class Form1 : Form
    {
        private readonly GestionServicios.Data.Connection.DatabaseConnection? _databaseConnection;
        private readonly ConfiguracionService? _configuracionService;
        private readonly IdiomaService _idiomaService;

        private string _idioma = "es";

        /// <summary>
        /// Constructor utilizado por el diseñador de Windows Forms.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            _idiomaService = new IdiomaService();
        }

        /// <summary>
        /// Inicializa el formulario con la conexión a la base de datos.
        /// </summary>
        public Form1(GestionServicios.Data.Connection.DatabaseConnection databaseConnection)
        {
            InitializeComponent();

            _idiomaService = new IdiomaService();

            _databaseConnection = databaseConnection
                ?? throw new ArgumentNullException(nameof(databaseConnection));

            string rutaConfiguracion = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "appsettings.json");

            _configuracionService = new ConfiguracionService(rutaConfiguracion);

            CargarNombreComercial();
            AplicarIdioma();

            var repository =
                new GestionServicios.Data.Repositories.DatabaseTestRepository(
                    _databaseConnection);

            bool conectado = repository.TestConnection();

            MessageBox.Show(
                conectado
                    ? T("MenuConexionExitosa")
                    : T("MenuConexionError"),
                T("MenuTituloConexion"),
                MessageBoxButtons.OK,
                conectado ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        /// <summary>
        /// Obtiene el texto correspondiente al idioma configurado.
        /// </summary>
        /// <param name="clave">Clave de traducción.</param>
        /// <returns>Texto traducido.</returns>
        private string T(string clave)
        {
            return _idiomaService.ObtenerTexto(clave, _idioma);
        }

        /// <summary>
        /// Aplica las traducciones a los botones de la ventana principal.
        /// </summary>
        private void AplicarIdioma()
        {
            btnClientes.Text = T("MenuClientes");
            btnEquipos.Text = T("MenuEquipos");
            btnTecnicos.Text = T("MenuTecnicos");
            btnServicios.Text = T("MenuServicios");
            btnRefacciones.Text = T("MenuRefacciones");
            btnMovimientosInventario.Text = T("MenuMovimientos");
            btnOrdenesServicio.Text = T("MenuOrdenes");
            btnConsultaOrdenes.Text = T("MenuConsultarOrdenes");
            btnAgendaServicios.Text = T("MenuAgenda");
            btnDashboard.Text = T("MenuDashboard");
            btnConfiguracion.Text = $"⚙ {T("MenuConfiguracion")}";
            btnImportarRefacciones.Text = T("ImportacionImportar");
        }

        /// <summary>
        /// Carga el nombre comercial y el idioma desde la configuración.
        /// </summary>
        private void CargarNombreComercial()
        {
            try
            {
                ConfiguracionNegocio configuracion =
                    _configuracionService!.CargarConfiguracion();

                _idioma = configuracion.IdiomaPredeterminado;

                Text = $"{configuracion.NombreComercial} - {T("MenuTituloAplicacion")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("MenuErrorConfiguracion"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Abre el formulario de gestión de clientes.
        /// </summary>
        private void btnClientes_Click(object? sender, EventArgs e)
        {
            using FrmClientes formularioClientes =
                new FrmClientes(_databaseConnection!);

            formularioClientes.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de gestión de equipos.
        /// </summary>
        private void btnEquipos_Click(object? sender, EventArgs e)
        {
            using FrmEquipos formularioEquipos =
                new FrmEquipos(_databaseConnection!);

            formularioEquipos.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de gestión de técnicos.
        /// </summary>
        private void btnTecnicos_Click(object? sender, EventArgs e)
        {
            using FrmTecnicos formularioTecnicos =
                new FrmTecnicos(_databaseConnection!);

            formularioTecnicos.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de gestión de servicios.
        /// </summary>
        private void btnServicios_Click(object? sender, EventArgs e)
        {
            using FrmServicios formularioServicios =
                new FrmServicios(_databaseConnection!);

            formularioServicios.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de gestión de refacciones.
        /// </summary>
        private void btnRefacciones_Click(object sender, EventArgs e)
        {
            FrmRefacciones formulario =
                new FrmRefacciones(_databaseConnection!);

            formulario.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de movimientos de inventario.
        /// </summary>
        private void btnMovimientosInventario_Click(object sender, EventArgs e)
        {
            FrmMovimientosInventario formulario =
                new FrmMovimientosInventario(_databaseConnection!);

            formulario.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de gestión de órdenes de servicio.
        /// </summary>
        private void btnOrdenesServicio_Click(object sender, EventArgs e)
        {
            FrmOrdenesServicio formulario =
                new FrmOrdenesServicio(_databaseConnection!);

            formulario.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de consulta de órdenes de servicio.
        /// </summary>
        private void btnConsultaOrdenes_Click(object? sender, EventArgs e)
        {
            using FrmConsultaOrdenes formulario =
                new FrmConsultaOrdenes(_databaseConnection!);

            formulario.ShowDialog();
        }

        /// <summary>
        /// Abre el formulario de agenda semanal de servicios.
        /// </summary>
        private void btnAgendaServicios_Click(object? sender, EventArgs e)
        {
            using FrmAgendaServicios formulario =
                new FrmAgendaServicios(_databaseConnection!);

            formulario.ShowDialog();
        }

        /// <summary>
        /// Abre el dashboard como una ventana independiente.
        /// Evita abrir varias instancias del mismo formulario.
        /// </summary>
        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            foreach (Form formulario in Application.OpenForms)
            {
                if (formulario is FrmDashboard)
                {
                    formulario.Activate();
                    return;
                }
            }

            FrmDashboard dashboard =
                new FrmDashboard(_databaseConnection!);

            dashboard.Show();
        }

        /// <summary>
        /// Abre el formulario de configuración del negocio.
        /// Actualiza el idioma de la ventana principal si se guardan cambios.
        /// </summary>
        private void btnConfiguracion_Click(object? sender, EventArgs e)
        {
            if (_configuracionService == null)
            {
                MessageBox.Show(
                    "No se pudo inicializar la configuración.",
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            using FrmConfiguracion formulario = new FrmConfiguracion(
                _configuracionService,
                _idiomaService,
                _idioma);

            if (formulario.ShowDialog() == DialogResult.OK)
            {
                CargarNombreComercial();
                AplicarIdioma();
            }
        }

        /// <summary>
        /// Abre el formulario de importación de refacciones CSV.
        /// </summary>
        private void btnImportarRefacciones_Click(object sender, EventArgs e)
        {
            using FrmImportarCSV formulario =
                new FrmImportarCSV(_databaseConnection!, _idioma);

            formulario.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}