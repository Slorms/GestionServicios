using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Domain.Entities;
using GestionServicios.Services.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionServicios.Forms
{
    public partial class FrmServicios : Form
    {
        private readonly IdiomaService _idiomaService;
        private readonly string _idioma;
        private readonly ServicioRepository _servicioRepository;
        private int? _idServicioSeleccionado;

        /// Inicializa el formulario y configura el repositorio de servicios.
        /// </summary>
        /// <param name="databaseConnection">Conexión a la base de datos.</param>
        public FrmServicios(DatabaseConnection databaseConnection)
        {
            InitializeComponent();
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

            _servicioRepository = new ServicioRepository(databaseConnection);

            ConfigurarTabla();
            CargarServicios();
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
            Text = T("TituloServicios");
            lblTitulo.Text = T("TituloServicios");
            lblSubtitulo.Text = T("SubtituloServicios");
            lblBuscar.Text = T("BuscarServicio");

            grpDatosServicio.Text = T("DatosServicio");

            lblNombre.Text = T("NombreServicio");
            lblPrecio.Text = T("PrecioServicio");
            lblDuracion.Text = T("DuracionServicio");
            lblDescripcion.Text = T("Descripcion");

            btnBuscar.Text = T("Buscar");
            btnGuardar.Text = T("Guardar");
            btnActualizar.Text = T("Actualizar");
            btnDesactivar.Text = T("Desactivar");
            btnLimpiar.Text = T("Limpiar");
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);

            lblListaServicios.Text = T("ListaServicios");
        }

        /// <summary>
        /// Traduce los encabezados de las columnas de servicios.
        /// </summary>
        private void TraducirColumnas()
        {
            if (dgvServicios.Columns.Count == 0)
            {
                return;
            }

            if (dgvServicios.Columns.Contains("IdServicio"))
                dgvServicios.Columns["IdServicio"]!.HeaderText = T("ColumnaID");

            if (dgvServicios.Columns.Contains("Nombre"))
                dgvServicios.Columns["Nombre"]!.HeaderText = T("ColumnaNombreServicio");

            if (dgvServicios.Columns.Contains("Descripcion"))
                dgvServicios.Columns["Descripcion"]!.HeaderText = T("ColumnaDescripcion");

            if (dgvServicios.Columns.Contains("Precio"))
                dgvServicios.Columns["Precio"]!.HeaderText = T("ColumnaPrecio");

            if (dgvServicios.Columns.Contains("DuracionMinutos"))
                dgvServicios.Columns["DuracionMinutos"]!.HeaderText = T("ColumnaDuracion");

            if (dgvServicios.Columns.Contains("Activo"))
                dgvServicios.Columns["Activo"]!.HeaderText = T("ColumnaActivo");
        }

        /// <summary>
        /// Configura las propiedades visuales de la tabla de servicios.
        /// </summary>
        private void ConfigurarTabla()
        {
            dgvServicios.AutoGenerateColumns = true;
            dgvServicios.ReadOnly = true;
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicios.MultiSelect = false;
            dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicios.RowHeadersVisible = false;
        }

        /// <summary>
        /// Consulta y muestra los servicios registrados en la base de datos.
        /// </summary>
        private void CargarServicios()
        {
            List<Servicio> servicios = _servicioRepository.ObtenerTodos();

            dgvServicios.DataSource = null;
            dgvServicios.DataSource = servicios;

            TraducirColumnas();
        }


        /// <summary>
        /// Registra un nuevo servicio en la base de datos.
        /// </summary>
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    T("NombreServicioObligatorio"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio) ||
                precio <= 0)
            {
                MessageBox.Show(
                    T("PrecioServicioInvalido"),
                    T("Validacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Servicio servicio = new Servicio
                {
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                        ? string.Empty
                        : txtDescripcion.Text.Trim(),
                    Precio = precio,
                    DuracionMinutos = (int)nudDuracion.Value
                };

                int idServicio = _servicioRepository.Agregar(servicio);

                MessageBox.Show(
                    string.Format(T("ServicioRegistrado"), idServicio),
                    T("RegistroExitoso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarServicios();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorRegistrarServicio"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza los datos del servicio seleccionado.
        /// </summary>
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (_idServicioSeleccionado == null)
            {
                MessageBox.Show(
                    T("SeleccionarServicio"),
                    T("ServicioNoSeleccionado"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    T("NombreServicioObligatorio"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio) ||
                precio <= 0)
            {
                MessageBox.Show(
                    T("PrecioServicioInvalido"),
                    T("Validacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Servicio servicio = new Servicio
                {
                    IdServicio = _idServicioSeleccionado.Value,
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                        ? string.Empty
                        : txtDescripcion.Text.Trim(),
                    Precio = precio,
                    DuracionMinutos = (int)nudDuracion.Value
                };

                bool actualizado = _servicioRepository.Actualizar(servicio);

                if (actualizado)
                {
                    MessageBox.Show(
                        T("ServicioActualizado"),
                        T("ActualizacionExitosa"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarServicios();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(
                        T("ServicioNoEncontrado"),
                        T("OperacionNoRealizada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorActualizarServicio"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Desactiva el servicio seleccionado sin eliminarlo de la base de datos.
        /// </summary>
        private void btnDesactivar_Click(object? sender, EventArgs e)
        {
            if (_idServicioSeleccionado == null)
            {
                MessageBox.Show(
                    T("SeleccionarServicio"),
                    T("ServicioNoSeleccionado"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                T("PreguntaDesactivarServicio"),
                T("ConfirmarDesactivacion"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool desactivado = _servicioRepository.Desactivar(
                    _idServicioSeleccionado.Value);

                if (desactivado)
                {
                    MessageBox.Show(
                        T("ServicioDesactivado"),
                        T("OperacionExitosa"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarServicios();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(
                        T("NoDesactivarServicio"),
                        T("OperacionNoRealizada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorDesactivarServicio"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia los campos del formulario y elimina la selección actual.
        /// </summary>
        private void LimpiarCampos()
        {
            _idServicioSeleccionado = null;

            txtNombre.Clear();
            txtPrecio.Clear();
            txtDescripcion.Clear();

            nudDuracion.Value = 60;

            dgvServicios.ClearSelection();
        }

        /// <summary>
        /// Ejecuta la limpieza de los campos del formulario.
        /// </summary>
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Busca servicios por nombre o descripción.
        /// </summary>
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            try
            {
                string criterio = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(criterio))
                {
                    CargarServicios();
                    LimpiarCampos();
                    return;
                }

                List<Servicio> servicios = _servicioRepository.Buscar(criterio);

                dgvServicios.DataSource = null;
                dgvServicios.DataSource = servicios;

                TraducirColumnas();

                LimpiarCampos();

                if (servicios.Count == 0)
                {
                    MessageBox.Show(
                        T("NoServiciosEncontrados"),
                        T("SinResultados"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorBuscarServicios"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los datos del servicio seleccionado en los controles.
        /// </summary>
        private void dgvServicios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (dgvServicios.Rows[e.RowIndex].DataBoundItem is not Servicio servicio)
            {
                return;
            }

            _idServicioSeleccionado = servicio.IdServicio;

            txtNombre.Text = servicio.Nombre;
            txtPrecio.Text = servicio.Precio.ToString("0.00");
            txtDescripcion.Text = servicio.Descripcion ?? string.Empty;

            nudDuracion.Value = Math.Clamp(
                servicio.DuracionMinutos,
                (int)nudDuracion.Minimum,
                (int)nudDuracion.Maximum);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
