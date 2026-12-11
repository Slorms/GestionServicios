
using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Services.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace GestionServicios.Forms
{
    public partial class FrmDashboard : Form
    {
        private readonly DashboardRepository _dashboardRepository;

        /// <summary>
        /// Servicio encargado de proporcionar las traducciones.
        /// </summary>
        private readonly IdiomaService _idiomaService;

        /// <summary>
        /// Idioma configurado para el formulario.
        /// </summary>
        private readonly string _idioma;

        /// <summary>
        /// Inicializa el dashboard y carga la configuración del idioma.
        /// </summary>
        /// <param name="databaseConnection">Conexión a la base de datos.</param>
        public FrmDashboard(DatabaseConnection databaseConnection)
        {
            InitializeComponent();

            _dashboardRepository = new DashboardRepository(databaseConnection);

            string rutaConfiguracion = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "appsettings.json");

            ConfiguracionService configuracionService =
                new ConfiguracionService(rutaConfiguracion);

            ConfiguracionNegocio configuracion =
                configuracionService.CargarConfiguracion();

            _idioma = configuracion.IdiomaPredeterminado;
            _idiomaService = new IdiomaService();

            AplicarIdioma();

            ConfigurarTabla();

            dgvProximasOrdenes.CellFormatting +=
                dgvProximasOrdenes_CellFormatting;

            CargarDashboard();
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
        /// Aplica las traducciones a los controles del dashboard.
        /// </summary>
        private void AplicarIdioma()
        {
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);
            Text = T("DashboardTituloVentana");

            label1.Text = T("DashboardTituloPrincipal");
            label2.Text = T("DashboardSubtitulo");

            btnActualizarDashboard.Text =
                $"↻ {T("DashboardActualizar")}";

            lblTituloPendientes.Text =
                T("DashboardOrdenesPendientes");

            lblTituloProceso.Text =
                T("DashboardOrdenesEnProceso");

            lblTituloFinalizadas.Text =
                T("DashboardOrdenesFinalizadas");

            lblTituloCanceladas.Text =
                T("DashboardOrdenesCanceladas");

            lblTituloIngresos.Text =
                T("DashboardIngresosGenerados");

            lblIngresosMes.Text =
                T("DashboardIngresosMes");

            lblIngresosHoy.Text =
                T("DashboardIngresosHoy");

            lblTituloProximasOrdenes.Text =
                T("DashboardProximasOrdenes");

            lblSinProximasOrdenes.Text =
                T("DashboardSinProximasOrdenes");
        }

        /// <summary>
        /// Configura las columnas de la tabla de próximas órdenes.
        /// </summary>
        private void ConfigurarTabla()
        {
            dgvProximasOrdenes.Columns.Clear();

            string formatoFecha =
                _idioma.StartsWith(
                    "en",
                    StringComparison.OrdinalIgnoreCase)
                    ? "MM/dd hh:mm tt"
                    : "dd/MM HH:mm";

            dgvProximasOrdenes.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "IdOrdenServicio",
                    HeaderText = T("DashboardColumnaOrden"),
                    DataPropertyName = "IdOrdenServicio"
                });

            dgvProximasOrdenes.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Cliente",
                    HeaderText = T("DashboardColumnaCliente"),
                    DataPropertyName = "Cliente"
                });

            dgvProximasOrdenes.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "FechaHoraInicio",
                    HeaderText = T("DashboardColumnaFechaHora"),
                    DataPropertyName = "FechaHoraInicio",
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = formatoFecha
                    }
                });

            dgvProximasOrdenes.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Estado",
                    HeaderText = T("DashboardColumnaEstado"),
                    DataPropertyName = "Estado"
                });

            dgvProximasOrdenes.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Equipo",
                    HeaderText = T("DashboardColumnaEquipo"),
                    DataPropertyName = "Equipo"
                });

            dgvProximasOrdenes.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Tecnico",
                    HeaderText = T("DashboardColumnaTecnico"),
                    DataPropertyName = "Tecnico"
                });
        }

        /// <summary>
        /// Traduce visualmente los estados mostrados en la tabla.
        /// </summary>
        /// <param name="sender">Tabla que genera el evento.</param>
        /// <param name="e">Datos del formato de la celda.</param>
        private void dgvProximasOrdenes_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvProximasOrdenes.Columns[e.ColumnIndex].Name != "Estado" ||
                e.Value == null)
            {
                return;
            }

            string estado = e.Value.ToString() ?? string.Empty;

            e.Value = estado switch
            {
                "Pendiente" => T("EstadoPendiente"),
                "EnProceso" => T("EstadoEnProceso"),
                "Finalizada" => T("EstadoFinalizada"),
                "Cancelada" => T("EstadoCancelada"),
                _ => estado
            };

            e.FormattingApplied = true;
        }

        /// <summary>
        /// Consulta y actualiza todos los indicadores del dashboard.
        /// </summary>
        private void CargarDashboard()
        {
            try
            {
                CargarIndicadores();
                CargarIngresos();
                CargarProximasOrdenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(
                        T("DashboardErrorCargar"),
                        ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza las tarjetas con las cantidades de órdenes por estado.
        /// </summary>
        private void CargarIndicadores()
        {
            Dictionary<string, int> cantidades =
                _dashboardRepository.ObtenerConteoOrdenes();

            lblValorPendientes.Text =
                ObtenerCantidad(cantidades, "Pendiente").ToString();

            lblValorProceso.Text =
                ObtenerCantidad(cantidades, "EnProceso").ToString();

            lblValorFinalizadas.Text =
                ObtenerCantidad(cantidades, "Finalizada").ToString();

            lblValorCanceladas.Text =
                ObtenerCantidad(cantidades, "Cancelada").ToString();
        }

        /// <summary>
        /// Obtiene una cantidad del diccionario o devuelve cero.
        /// </summary>
        /// <param name="cantidades">Cantidades agrupadas por estado.</param>
        /// <param name="estado">Estado que se desea consultar.</param>
        /// <returns>Cantidad de órdenes del estado indicado.</returns>
        private int ObtenerCantidad(
            Dictionary<string, int> cantidades,
            string estado)
        {
            return cantidades.TryGetValue(estado, out int cantidad)
                ? cantidad
                : 0;
        }

        /// <summary>
        /// Actualiza los ingresos del día y del mes actual.
        /// </summary>
        private void CargarIngresos()
        {
            decimal ingresosMes =
                _dashboardRepository.ObtenerIngresosMes();

            decimal ingresosHoy =
                _dashboardRepository.ObtenerIngresosHoy();

            lblValorIngresosMes.Text =
                ingresosMes.ToString("C2");

            lblValorIngresosHoy.Text =
                ingresosHoy.ToString("C2");
        }

        /// <summary>
        /// Carga las próximas órdenes y controla el mensaje de tabla vacía.
        /// </summary>
        private void CargarProximasOrdenes()
        {
            DataTable ordenes =
                _dashboardRepository.ObtenerProximasOrdenes();

            dgvProximasOrdenes.DataSource = ordenes;

            bool sinOrdenes = ordenes.Rows.Count == 0;

            lblSinProximasOrdenes.Visible = sinOrdenes;
            dgvProximasOrdenes.Visible = !sinOrdenes;
        }

        /// <summary>
        /// Actualiza los indicadores, ingresos y próximas órdenes.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnActualizarDashboard_Click(
            object? sender,
            EventArgs e)
        {
            CargarDashboard();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
