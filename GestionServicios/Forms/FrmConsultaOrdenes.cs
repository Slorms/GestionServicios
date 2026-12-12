using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Domain.Enums;
using GestionServicios.Services.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace GestionServicios.Forms
{
    public partial class FrmConsultaOrdenes : Form
    {
        /// <summary>
        /// Servicio encargado de proporcionar las traducciones.
        /// </summary>
        private readonly IdiomaService _idiomaService;

        /// <summary>
        /// Idioma configurado para el formulario.
        /// </summary>
        private readonly string _idioma;
        private readonly OrdenServicioRepository _ordenRepository;
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Inicializa el formulario de consulta de órdenes.
        /// </summary>
        public FrmConsultaOrdenes(DatabaseConnection databaseConnection)
        {
            InitializeComponent();

            _databaseConnection = databaseConnection;
            _ordenRepository = new OrdenServicioRepository(databaseConnection);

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
            ConfigurarFiltros();

            dgvOrdenes.CellFormatting += dgvOrdenes_CellFormatting;

            CargarOrdenes();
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
        /// Aplica las traducciones a los controles del formulario.
        /// </summary>
        private void AplicarIdioma()
        {
            Text = T("TituloConsultaOrdenes");
            lblTitulo.Text = T("TituloConsultaOrdenes");
            lblSubtitulo.Text = T("SubtituloConsultaOrdenes");

            lblFiltros.Text = T("FiltrosBusquedaOrdenes");
            lblBuscar.Text = T("BuscarOrdenCliente");
            lblEstadoFiltro.Text = T("EstadoFiltroOrdenes");
            lblFechaInicio.Text = T("FechaDesdeOrdenes");
            lblFechaFin.Text = T("FechaHastaOrdenes");

            btnBuscar.Text = T("Buscar");
            btnLimpiarFiltros.Text = T("LimpiarFiltrosOrdenes");
            btnVerDetalles.Text = T("VerDetallesOrden");
            btnActualizarEstado.Text = T("ActualizarEstadoOrden");
            btnCerrar.Text = T("CerrarFormulario");
            btnExportarCSV.Text = T("ExportarCSV");
        }

        /// <summary>
        /// Configura las columnas y la presentación de la tabla según el idioma.
        /// </summary>
        private void ConfigurarTabla()
        {
            dgvOrdenes.AutoGenerateColumns = false;
            dgvOrdenes.Columns.Clear();

            dgvOrdenes.Columns.Add("IdOrdenServicio", T("ColumnaNumeroOrden"));
            dgvOrdenes.Columns.Add("Cliente", T("ColumnaClienteOrden"));
            dgvOrdenes.Columns.Add("Equipo", T("ColumnaEquipoOrden"));
            dgvOrdenes.Columns.Add("Tecnico", T("ColumnaTecnicoOrden"));
            dgvOrdenes.Columns.Add("FechaHoraInicio", T("ColumnaFechaInicioOrden"));
            dgvOrdenes.Columns.Add("FechaHoraFin", T("ColumnaFechaFinOrden"));
            dgvOrdenes.Columns.Add("Total", T("ColumnaTotalOrden"));
            dgvOrdenes.Columns.Add("Estado", T("ColumnaEstadoOrden"));

            dgvOrdenes.Columns["IdOrdenServicio"].DataPropertyName = "IdOrdenServicio";
            dgvOrdenes.Columns["Cliente"].DataPropertyName = "Cliente";
            dgvOrdenes.Columns["Equipo"].DataPropertyName = "Equipo";
            dgvOrdenes.Columns["Tecnico"].DataPropertyName = "Tecnico";
            dgvOrdenes.Columns["FechaHoraInicio"].DataPropertyName = "FechaHoraInicio";
            dgvOrdenes.Columns["FechaHoraFin"].DataPropertyName = "FechaHoraFin";
            dgvOrdenes.Columns["Total"].DataPropertyName = "Total";
            dgvOrdenes.Columns["Estado"].DataPropertyName = "Estado";

            dgvOrdenes.Columns["FechaHoraInicio"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvOrdenes.Columns["FechaHoraFin"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvOrdenes.Columns["Total"].DefaultCellStyle.Format = "C2";

            dgvOrdenes.Columns["IdOrdenServicio"].FillWeight = 60;
            dgvOrdenes.Columns["Cliente"].FillWeight = 110;
            dgvOrdenes.Columns["Equipo"].FillWeight = 100;
            dgvOrdenes.Columns["Tecnico"].FillWeight = 100;
            dgvOrdenes.Columns["FechaHoraInicio"].FillWeight = 110;
            dgvOrdenes.Columns["FechaHoraFin"].FillWeight = 110;
            dgvOrdenes.Columns["Total"].FillWeight = 75;
            dgvOrdenes.Columns["Estado"].FillWeight = 80;
        }

        /// <summary>
        /// Traduce visualmente los estados de las órdenes en la tabla.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos de formato de la celda.</param>
        private void dgvOrdenes_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOrdenes.Columns[e.ColumnIndex].Name != "Estado" ||
                e.Value == null)
            {
                return;
            }

            string estado = e.Value.ToString() ?? "";

            if (Enum.TryParse(
                estado,
                out EstadoOrdenServicio estadoOrden))
            {
                e.Value = estadoOrden switch
                {
                    EstadoOrdenServicio.Pendiente => T("EstadoPendiente"),
                    EstadoOrdenServicio.EnProceso => T("EstadoEnProceso"),
                    EstadoOrdenServicio.Finalizada => T("EstadoFinalizada"),
                    EstadoOrdenServicio.Cancelada => T("EstadoCancelada"),
                    _ => estado
                };

                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Configura las opciones iniciales de los filtros de búsqueda.
        /// </summary>
        private void ConfigurarFiltros()
        {
            List<KeyValuePair<string, string>> estados =
                new List<KeyValuePair<string, string>>
                {
            new KeyValuePair<string, string>(
                T("FiltroTodos"), ""),

            new KeyValuePair<string, string>(
                T("EstadoPendiente"), "Pendiente"),

            new KeyValuePair<string, string>(
                T("EstadoEnProceso"), "EnProceso"),

            new KeyValuePair<string, string>(
                T("EstadoFinalizada"), "Finalizada"),

            new KeyValuePair<string, string>(
                T("EstadoCancelada"), "Cancelada")
                };

            cmbEstadoFiltro.DataSource = null;
            cmbEstadoFiltro.DisplayMember = "Key";
            cmbEstadoFiltro.ValueMember = "Value";
            cmbEstadoFiltro.DataSource = estados;

            cmbEstadoFiltro.SelectedIndex = 0;

            dtpDesde.Value = new DateTime(2000, 1, 1);
            dtpHasta.Value = DateTime.Today;
        }

        /// <summary>
        /// Carga las órdenes aplicando los filtros seleccionados.
        /// </summary>
        private void CargarOrdenes()
        {
            try
            {
                string texto = txtBuscar.Text.Trim();

                // Se obtiene el valor interno, no el texto traducido.
                string estado = cmbEstadoFiltro.SelectedValue?.ToString() ?? "";

                DataTable tabla = _ordenRepository.ObtenerOrdenesConsulta(
                    texto,
                    estado,
                    dtpDesde.Value,
                    dtpHasta.Value);

                dgvOrdenes.DataSource = null;
                dgvOrdenes.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorConsultarOrdenes"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Ejecuta la búsqueda con los filtros seleccionados.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show(
                    T("FechaInicialPosterior"),
                    T("TituloFechasIncorrectas"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            CargarOrdenes();
        }

        /// <summary>
        /// Limpia los filtros y muestra nuevamente todas las órdenes.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnLimpiarFiltros_Click(object? sender, EventArgs e)
        {
            txtBuscar.Clear();
            cmbEstadoFiltro.SelectedIndex = 0;

            dtpDesde.Value = new DateTime(2000, 1, 1);
            dtpHasta.Value = DateTime.Today;

            CargarOrdenes();
        }

        /// <summary>
        /// Abre el detalle de la orden seleccionada en la tabla.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnVerDetalles_Click(object? sender, EventArgs e)
        {
            if (dgvOrdenes.CurrentRow == null)
            {
                MessageBox.Show(
                    T("SeleccionarOrdenDetalles"),
                    T("TituloOrdenNoSeleccionada"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int idOrden = Convert.ToInt32(
                dgvOrdenes.CurrentRow.Cells["IdOrdenServicio"].Value);

            using FrmDetalleOrden formulario =
                new FrmDetalleOrden(_databaseConnection, idOrden);

            formulario.ShowDialog(this);
        }

        /// <summary>
        /// Abre el formulario para actualizar el estado de la orden seleccionada.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnActualizarEstado_Click(object? sender, EventArgs e)
        {
            if (dgvOrdenes.CurrentRow == null)
            {
                MessageBox.Show(
                    T("SeleccionarOrdenEstado"),
                    T("TituloOrdenNoSeleccionada"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int idOrden = Convert.ToInt32(
                dgvOrdenes.CurrentRow.Cells["IdOrdenServicio"].Value);

            // Se obtiene el valor original, no el texto traducido de la celda.
            string estadoTexto = Convert.ToString(
                dgvOrdenes.CurrentRow.Cells["Estado"].Value) ?? "";

            if (!Enum.TryParse(
                estadoTexto,
                out EstadoOrdenServicio estadoActual))
            {
                MessageBox.Show(
                    T("EstadoOrdenNoValido"),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            using FrmActualizarEstado formulario =
                new FrmActualizarEstado(
                    _databaseConnection,
                    idOrden,
                    estadoActual);

            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                CargarOrdenes();
            }
        }

        /// <summary>
        /// Cierra el formulario de consulta.
        /// </summary>
        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Exporta las órdenes consultadas a un archivo CSV.
        /// </summary>


        private void btnExportarCSV_Click(object? sender, EventArgs e)
        {
            if (dgvOrdenes.Rows.Count == 0)
            {
                MessageBox.Show(
                    T("SinOrdenesExportar"),
                    T("TituloExportacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using SaveFileDialog guardar = new SaveFileDialog
            {
                Title = T("TituloGuardarOrdenesCSV"),
                Filter = $"{T("ArchivoCSV")} (*.csv)|*.csv",
                FileName = $"OrdenesServicio_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                DefaultExt = "csv",
                AddExtension = true
            };

            if (guardar.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                DataTable tabla = (DataTable)dgvOrdenes.DataSource!;

                using StreamWriter escritor = new StreamWriter(
                    guardar.FileName,
                    false,
                    new System.Text.UTF8Encoding(true));

                // Encabezados
                List<string> encabezados = new List<string>();

                foreach (DataColumn columna in tabla.Columns)
                {
                    string encabezado = dgvOrdenes.Columns[columna.ColumnName]
                        .HeaderText;

                    encabezados.Add(EscaparCSV(encabezado));
                }

                escritor.WriteLine(string.Join(",", encabezados));

                // Registros
                foreach (DataRow fila in tabla.Rows)
                {
                    List<string> valores = new List<string>();

                    foreach (DataColumn columna in tabla.Columns)
                    {
                        object dato = fila[columna];

                        string valor = dato == DBNull.Value
                            ? ""
                            : dato switch
                            {
                                DateTime fecha => fecha.ToString(
                                    "yyyy-MM-dd HH:mm:ss",
                                    CultureInfo.InvariantCulture),

                                decimal numero => numero.ToString(
                                    CultureInfo.InvariantCulture),

                                _ => dato.ToString() ?? ""
                            };

                        valores.Add(EscaparCSV(valor));
                    }

                    escritor.WriteLine(string.Join(",", valores));
                }

                MessageBox.Show(
                    T("OrdenesExportadasCorrectamente"),
                    T("TituloExportacionExitosa"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorExportarOrdenes"), ex.Message),
                    T("TituloErrorExportacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private string EscaparCSV(string valor)
        {
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }
    }
}
