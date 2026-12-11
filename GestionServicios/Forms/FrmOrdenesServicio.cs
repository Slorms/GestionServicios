using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Domain.Entities;
using GestionServicios.Domain.Enums;
using GestionServicios.Services.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionServicios.Forms
{
    public partial class FrmOrdenesServicio : Form
    {
        /// <summary>
        /// Servicio encargado de proporcionar las traducciones de la interfaz.
        /// </summary>
        private readonly IdiomaService _idiomaService;

        /// <summary>
        /// Idioma configurado para el formulario.
        /// </summary>
        private readonly string _idioma;
        /// <summary>
        /// Servicio encargado de administrar la configuración del negocio.
        /// </summary>
        private readonly ConfiguracionService _configuracionService;
        private readonly OrdenServicioRepository _ordenRepository;
        private readonly ClienteRepository _clienteRepository;
        private readonly EquipoRepository _equipoRepository;
        private readonly TecnicoRepository _tecnicoRepository;
        private readonly ServicioRepository _servicioRepository;
        private readonly RefaccionRepository _refaccionRepository;

        private readonly BindingList<DetalleOrdenServicio> _detalles =
            new BindingList<DetalleOrdenServicio>();

        private int _idOrdenSeleccionada = 0;
        private decimal _subtotal = 0;
        private decimal _impuesto = 0;
        private decimal _total = 0;

        /// <summary>
        /// Inicializa el formulario de gestión de órdenes de servicio.
        /// </summary>
        /// <param name="databaseConnection">Conexión a la base de datos.</param>
        public FrmOrdenesServicio(DatabaseConnection databaseConnection)
        {
            InitializeComponent();
            string rutaConfiguracion = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "appsettings.json");

            _configuracionService = new ConfiguracionService(rutaConfiguracion);

            ConfiguracionNegocio configuracion =
                _configuracionService.CargarConfiguracion();

            _idioma = configuracion.IdiomaPredeterminado;
            _idiomaService = new IdiomaService();

            AplicarIdioma();

            _ordenRepository = new OrdenServicioRepository(databaseConnection);
            _clienteRepository = new ClienteRepository(databaseConnection);
            _equipoRepository = new EquipoRepository(databaseConnection);
            _tecnicoRepository = new TecnicoRepository(databaseConnection);
            _servicioRepository = new ServicioRepository(databaseConnection);
            _refaccionRepository = new RefaccionRepository(databaseConnection);

            ConfigurarFormulario();

            CargarClientes();
            CargarEquipos();
            CargarTecnicos();
            CargarEstados();

            cmbTipoDetalle.SelectedIndexChanged += cmbTipoDetalle_SelectedIndexChanged;

            CargarConceptos();
            ConfigurarDetalles();

            // Inicializa los totales con las traducciones del idioma configurado.
            CalcularTotales();

            cmbOrden.SelectedIndexChanged += cmbOrden_SelectedIndexChanged;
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
            Text = T("TituloOrdenes");
            lblTitulo.Text = T("TituloOrdenes");
            lblSubtitulo.Text = T("SubtituloOrdenes");

            grpDatosOrden.Text = T("DatosGeneralesOrden");
            lblCliente.Text = T("ClienteOrden");
            lblEquipo.Text = T("EquipoOrden");
            lblTecnico.Text = T("TecnicoOrden");
            lblFechaInicio.Text = T("FechaInicioOrden");
            lblFechaFin.Text = T("FechaFinOrden");
            lblEstado.Text = T("EstadoOrden");
            lblOrden.Text = T("OrdenActualizar");

            grpDiagnostico.Text = T("GrupoDiagnostico");
            lblDiagnostico.Text = T("DiagnosticoOrden");
            lblDescripcionTrabajo.Text = T("TrabajoOrden");

            grpDetallesOrden.Text = T("GrupoDetallesOrden");
            lblTipoDetalle.Text = T("TipoDetalleOrden");
            lblConcepto.Text = T("ConceptoDetalleOrden");
            lblCantidad.Text = T("CantidadDetalleOrden");
            btnAgregarDetalle.Text = T("AgregarDetalleOrden");

            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);
            btnGuardar.Text = T("GuardarOrden");
            btnActualizarEstado.Text = T("ActualizarEstadoOrden");
            btnLimpiar.Text = T("Limpiar");
        }

        /// <summary>
        /// Configura las propiedades iniciales de los controles del formulario.
        /// </summary>
        private void ConfigurarFormulario()
        {
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDetalle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConcepto.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbTipoDetalle.FormattingEnabled = true;
            cmbTipoDetalle.Format += cmbTipoDetalle_Format;

            cmbEstado.FormattingEnabled = true;
            cmbEstado.Format += cmbEstado_Format;

            cmbTipoDetalle.Items.Clear();
            cmbTipoDetalle.Items.Add("Servicio");
            cmbTipoDetalle.Items.Add("Refacción");
            cmbTipoDetalle.SelectedIndex = 0;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 1000;
            nudCantidad.Value = 1;

            dtpFechaInicio.Format = DateTimePickerFormat.Custom;
            dtpFechaInicio.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaInicio.ShowUpDown = true;

            dtpFechaFin.Format = DateTimePickerFormat.Custom;
            dtpFechaFin.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaFin.ShowUpDown = true;

            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now.AddHours(1);
        }

        /// <summary>
        /// Traduce visualmente los tipos de detalle sin cambiar sus valores internos.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos de formato.</param>
        private void cmbTipoDetalle_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem?.ToString() == "Servicio")
            {
                e.Value = T("OpcionServicio");
            }
            else if (e.ListItem?.ToString() == "Refacción")
            {
                e.Value = T("OpcionRefaccion");
            }
        }

        /// <summary>
        /// Traduce visualmente los estados de las órdenes.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos de formato.</param>
        private void cmbEstado_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is not EstadoOrdenServicio estado)
            {
                return;
            }

            e.Value = estado switch
            {
                EstadoOrdenServicio.Pendiente => T("EstadoPendiente"),
                EstadoOrdenServicio.EnProceso => T("EstadoEnProceso"),
                EstadoOrdenServicio.Finalizada => T("EstadoFinalizada"),
                EstadoOrdenServicio.Cancelada => T("EstadoCancelada"),
                _ => estado.ToString()
            };
        }

        /// <summary>
        /// Carga los clientes activos en el selector correspondiente.
        /// </summary>
        private void CargarClientes()
        {
            try
            {
                List<Cliente> clientes = _clienteRepository.ObtenerTodos();

                List<Cliente> activos = clientes.FindAll(c => c.Activo);

                cmbCliente.DataSource = null;
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";
                cmbCliente.DataSource = activos;
            }
            // CargarClientes()
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarClientesOrden"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los equipos pertenecientes al cliente seleccionado.
        /// </summary>
        private void CargarEquipos()
        {
            try
            {
                if (cmbCliente.SelectedValue == null ||
                    cmbCliente.SelectedValue is not int idCliente)
                {
                    cmbEquipo.DataSource = null;
                    return;
                }

                List<Equipo> equipos = _equipoRepository.ObtenerTodos();

                List<Equipo> equiposCliente = equipos.FindAll(e =>
                    e.Activo && e.IdCliente == idCliente);

                cmbEquipo.DataSource = null;
                cmbEquipo.DisplayMember = "Modelo";
                cmbEquipo.ValueMember = "IdEquipo";
                cmbEquipo.DataSource = equiposCliente;
            }
            // CargarEquipos()
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarEquiposOrden"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza la lista de equipos cuando cambia el cliente seleccionado.
        /// </summary>
        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarEquipos();
        }

        /// <summary>
        /// Carga los técnicos activos en el selector correspondiente.
        /// </summary>
        private void CargarTecnicos()
        {
            try
            {
                List<Tecnico> tecnicos = _tecnicoRepository.ObtenerTodos();

                List<Tecnico> activos = tecnicos.FindAll(t => t.Activo);

                cmbTecnico.DataSource = null;
                cmbTecnico.DisplayMember = "Nombre";
                cmbTecnico.ValueMember = "IdTecnico";
                cmbTecnico.DataSource = activos;
            }
            // CargarTecnicos()
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarTecnicosOrden"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga las órdenes registradas en el selector de órdenes.
        /// </summary>
        private void CargarOrdenes()
        {
            try
            {
                List<OrdenServicio> ordenes = _ordenRepository.ObtenerTodos();

                cmbOrden.DataSource = null;
                cmbOrden.DisplayMember = "IdOrdenServicio";
                cmbOrden.ValueMember = "IdOrdenServicio";
                cmbOrden.DataSource = ordenes;
            }
            // CargarOrdenes()
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarOrdenes"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Inicializa el selector de estados para el registro de nuevas órdenes.
        /// </summary>
        private void CargarEstados()
        {
            cmbEstado.DataSource = null;
            cmbEstado.Items.Clear();

            cmbEstado.Items.Add(EstadoOrdenServicio.Pendiente);
            cmbEstado.SelectedIndex = 0;

            cmbEstado.Enabled = false;
        }

        /// <summary>
        /// Configura las columnas de la tabla de detalles de la orden.
        /// </summary>
        private void ConfigurarDetalles()
        {
            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.Columns.Clear();

            dgvDetalles.ReadOnly = true;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.MultiSelect = false;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = T("ColumnaConceptoOrden"),
                DataPropertyName = "Descripcion"
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = T("ColumnaCantidad"),
                DataPropertyName = "Cantidad"
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrecioUnitario",
                HeaderText = T("ColumnaPrecioUnitarioOrden"),
                DataPropertyName = "PrecioUnitario",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Subtotal",
                HeaderText = T("ColumnaSubtotal"),
                DataPropertyName = "Subtotal",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvDetalles.DataSource = _detalles;
        }

        /// <summary>
        /// Carga los servicios o refacciones disponibles según el tipo seleccionado.
        /// </summary>
        private void CargarConceptos()
        {
            try
            {
                if (cmbTipoDetalle.SelectedItem == null)
                {
                    cmbConcepto.DataSource = null;
                    return;
                }

                string tipo = cmbTipoDetalle.SelectedItem.ToString()!;

                if (tipo == "Servicio")
                {
                    List<Servicio> servicios = _servicioRepository.ObtenerTodos();

                    List<Servicio> activos = servicios.FindAll(s => s.Activo);

                    cmbConcepto.DataSource = null;
                    cmbConcepto.DisplayMember = "Nombre";
                    cmbConcepto.ValueMember = "IdServicio";
                    cmbConcepto.DataSource = activos;
                }
                else
                {
                    List<Refaccion> refacciones = _refaccionRepository.ObtenerTodos();

                    List<Refaccion> activas = refacciones.FindAll(r => r.Activo);

                    cmbConcepto.DataSource = null;
                    cmbConcepto.DisplayMember = "Nombre";
                    cmbConcepto.ValueMember = "IdRefaccion";
                    cmbConcepto.DataSource = activas;
                }
            }
            // CargarConceptos()
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarConceptosOrden"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza los conceptos cuando cambia el tipo de detalle.
        /// </summary>
        private void cmbTipoDetalle_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarConceptos();
        }

        /// <summary>
        /// Calcula el subtotal, impuesto y total de los detalles agregados.
        /// </summary>
        private void CalcularTotales()
        {
            _subtotal = _detalles.Sum(d => d.Subtotal);

            ConfiguracionNegocio configuracion =
                _configuracionService.CargarConfiguracion();

            _impuesto = Math.Round(
                _subtotal * configuracion.TasaImpuesto, 2);

            _total = _subtotal + _impuesto;

            lblSubtotal.Text = string.Format(
                T("SubtotalOrden"), _subtotal.ToString("C2"));

            lblImpuesto.Text = string.Format(
                T("ImpuestoOrden"),
                _impuesto.ToString("C2"));

            lblTotal.Text = string.Format(
                T("TotalOrden"), _total.ToString("C2"));
        }

        /// <summary>
        /// Agrega un servicio o refacción a los detalles de la orden.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnAgregarDetalle_Click(object? sender, EventArgs e)
        {
            if (cmbConcepto.SelectedItem == null)
            {
                MessageBox.Show(
                    T("SeleccionarConceptoOrden"),
                    T("Aviso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string tipo = cmbTipoDetalle.SelectedItem?.ToString() ?? "";
            int cantidad = (int)nudCantidad.Value;

            DetalleOrdenServicio detalle = new DetalleOrdenServicio
            {
                Cantidad = cantidad,
                IdServicio = null,
                IdRefaccion = null
            };

            if (tipo == "Servicio")
            {
                Servicio servicio = (Servicio)cmbConcepto.SelectedItem;

                detalle.IdServicio = servicio.IdServicio;
                detalle.Descripcion = servicio.Nombre;
                detalle.PrecioUnitario = servicio.Precio;
            }
            else
            {
                Refaccion refaccion = (Refaccion)cmbConcepto.SelectedItem;

                if (refaccion.Stock < cantidad)
                {
                    MessageBox.Show(
                        T("StockInsuficienteOrden"),
                        T("TituloStockInsuficiente"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                detalle.IdRefaccion = refaccion.IdRefaccion;
                detalle.Descripcion = refaccion.Nombre;
                detalle.PrecioUnitario = refaccion.Precio;
            }

            detalle.Subtotal = Math.Round(
                detalle.Cantidad * detalle.PrecioUnitario, 2);

            _detalles.Add(detalle);

            CalcularTotales();

            nudCantidad.Value = 1;
        }

        /// <summary>
        /// Limpia los campos y detalles del formulario.
        /// </summary>
        private void LimpiarFormulario()
        {
            _detalles.Clear();

            cmbCliente.SelectedIndex = cmbCliente.Items.Count > 0 ? 0 : -1;
            cmbTecnico.SelectedIndex = cmbTecnico.Items.Count > 0 ? 0 : -1;
            cmbEstado.SelectedItem = EstadoOrdenServicio.Pendiente;
            cmbTipoDetalle.SelectedIndex = 0;

            txtDiagnostico.Clear();
            txtDescripcionTrabajo.Clear();

            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now.AddHours(1);

            nudCantidad.Value = 1;

            CalcularTotales();
        }

        /// <summary>
        /// Valida y registra una orden de servicio con todos sus detalles.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null ||
                cmbEquipo.SelectedValue == null ||
                cmbTecnico.SelectedValue == null)
            {
                MessageBox.Show(
                    T("SeleccionarDatosOrden"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_detalles.Count == 0)
            {
                MessageBox.Show(
                    T("AgregarDetalleObligatorio"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show(
                    T("DiagnosticoObligatorio"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDiagnostico.Focus();
                return;
            }

            if (dtpFechaFin.Value <= dtpFechaInicio.Value)
            {
                MessageBox.Show(
                    T("FechaFinInvalida"),
                    T("TituloFechasIncorrectas"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int idTecnico = Convert.ToInt32(cmbTecnico.SelectedValue);

            bool existeConflicto = _ordenRepository.ExisteConflictoHorario(
                idTecnico,
                dtpFechaInicio.Value,
                dtpFechaFin.Value);

            if (existeConflicto)
            {
                MessageBox.Show(
                    T("ConflictoHorarioTecnico"),
                    T("TituloConflictoAgenda"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                ConfiguracionNegocio configuracion =
                    _configuracionService.CargarConfiguracion();

                TimeSpan horaApertura =
                    TimeSpan.Parse(configuracion.HoraApertura);

                TimeSpan horaCierre =
                    TimeSpan.Parse(configuracion.HoraCierre);

                TimeSpan horaInicio = dtpFechaInicio.Value.TimeOfDay;
                TimeSpan horaFin = dtpFechaFin.Value.TimeOfDay;

                if (dtpFechaInicio.Value.Date != dtpFechaFin.Value.Date ||
                    horaInicio < horaApertura ||
                    horaFin > horaCierre)
                {
                    MessageBox.Show(
                        string.Format(
                            T("HorarioAtencionOrden"),
                            configuracion.HoraApertura,
                            configuracion.HoraCierre),
                        T("TituloHorarioFueraServicio"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                CalcularTotales();

                OrdenServicio orden = new OrdenServicio
                {
                    IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                    IdEquipo = Convert.ToInt32(cmbEquipo.SelectedValue),
                    IdTecnico = Convert.ToInt32(cmbTecnico.SelectedValue),
                    FechaHoraInicio = dtpFechaInicio.Value,
                    FechaHoraFin = dtpFechaFin.Value,
                    Diagnostico = txtDiagnostico.Text.Trim(),
                    DescripcionTrabajo = string.IsNullOrWhiteSpace(
                        txtDescripcionTrabajo.Text)
                        ? null
                        : txtDescripcionTrabajo.Text.Trim(),
                    Estado = EstadoOrdenServicio.Pendiente,
                    Subtotal = _subtotal,
                    Impuesto = _impuesto,
                    Total = _total,
                    FechaCreacion = DateTime.Now
                };

                int idOrden = _ordenRepository.Agregar(
                    orden,
                    new List<DetalleOrdenServicio>(_detalles));

                _idOrdenSeleccionada = idOrden;

                MessageBox.Show(
                    string.Format(
                        T("OrdenRegistradaMensaje"),
                        idOrden,
                        _subtotal.ToString("C2"),
                        _impuesto.ToString("C2"),
                        _total.ToString("C2")),
                    T("TituloOrdenRegistrada"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarOrdenes();
                cmbOrden.SelectedValue = idOrden;

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorRegistrarOrden"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza el estado de la orden seleccionada.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnActualizarEstado_Click(object? sender, EventArgs e)
        {
            if (cmbOrden.SelectedValue == null)
            {
                MessageBox.Show(
                    T("SeleccionarOrdenActualizar"),
                    T("TituloOrdenNoSeleccionada"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbEstado.SelectedItem is not EstadoOrdenServicio nuevoEstado)
            {
                MessageBox.Show(
                    T("SeleccionarEstadoOrden"),
                    T("Aviso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int idOrden = Convert.ToInt32(cmbOrden.SelectedValue);

                OrdenServicio? orden = _ordenRepository.ObtenerPorId(idOrden);

                if (orden == null)
                {
                    MessageBox.Show(
                        T("OrdenNoExiste"),
                        T("TituloOrdenNoEncontrada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    CargarOrdenes();
                    return;
                }

                _ordenRepository.ActualizarEstado(idOrden, nuevoEstado);

                MessageBox.Show(
                    string.Format(T("EstadoOrdenActualizado"), idOrden),
                    T("OperacionExitosa"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarOrdenes();
                cmbOrden.SelectedValue = idOrden;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorActualizarEstadoOrden"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Ejecuta la limpieza del formulario.
        /// </summary>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        /// <summary>
        /// Carga los estados permitidos según el estado actual de la orden seleccionada.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void cmbOrden_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbOrden.SelectedValue == null ||
                cmbOrden.SelectedValue is not int idOrden)
            {
                return;
            }

            try
            {
                OrdenServicio? orden = _ordenRepository.ObtenerPorId(idOrden);

                if (orden == null)
                {
                    return;
                }

                cmbEstado.DataSource = null;
                cmbEstado.Items.Clear();

                switch (orden.Estado)
                {
                    case EstadoOrdenServicio.Pendiente:

                        cmbEstado.Items.Add(EstadoOrdenServicio.EnProceso);
                        cmbEstado.Items.Add(EstadoOrdenServicio.Cancelada);
                        cmbEstado.Enabled = true;

                        break;

                    case EstadoOrdenServicio.EnProceso:

                        cmbEstado.Items.Add(EstadoOrdenServicio.Finalizada);
                        cmbEstado.Items.Add(EstadoOrdenServicio.Cancelada);
                        cmbEstado.Enabled = true;

                        break;

                    case EstadoOrdenServicio.Finalizada:
                    case EstadoOrdenServicio.Cancelada:

                        cmbEstado.Enabled = false;

                        break;
                }

                if (cmbEstado.Items.Count > 0)
                {
                    cmbEstado.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorConsultarOrden"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
