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
    public partial class FrmClientes : Form
    {
        /// <summary>
        /// Servicio encargado de administrar las traducciones.
        /// </summary>
        private readonly IdiomaService _idiomaService;

        /// <summary>
        /// Código del idioma configurado para el formulario.
        /// </summary>
        private readonly string _idioma;
        private readonly ClienteRepository _clienteRepository;
        private int? _idClienteSeleccionado;

        public FrmClientes(DatabaseConnection databaseConnection)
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

            _clienteRepository = new ClienteRepository(databaseConnection);

            ConfigurarTabla();
            CargarClientes();
        }

        /// <summary>
        /// Aplica las traducciones a los controles del formulario de clientes.
        /// </summary>
        private void AplicarIdioma()
        {
            Text = _idiomaService.ObtenerTexto("TituloClientes", _idioma);

            lblTitulo.Text = _idiomaService.ObtenerTexto("TituloClientes", _idioma);
            lblSubtitulo.Text = _idiomaService.ObtenerTexto("SubtituloClientes", _idioma);
            lblBuscar.Text = _idiomaService.ObtenerTexto("BuscarCliente", _idioma);

            grpDatosCliente.Text = _idiomaService.ObtenerTexto("DatosCliente", _idioma);

            lblNombre.Text = _idiomaService.ObtenerTexto("Nombre", _idioma);
            lblApellidos.Text = _idiomaService.ObtenerTexto("Apellidos", _idioma);
            lblTelefono.Text = _idiomaService.ObtenerTexto("Telefono", _idioma);
            lblCorreo.Text = _idiomaService.ObtenerTexto("Correo", _idioma);
            lblDireccion.Text = _idiomaService.ObtenerTexto("Direccion", _idioma);

            btnBuscar.Text = _idiomaService.ObtenerTexto("Buscar", _idioma);
            btnGuardar.Text = _idiomaService.ObtenerTexto("Guardar", _idioma);
            btnActualizar.Text = _idiomaService.ObtenerTexto("Actualizar", _idioma);
            btnDesactivar.Text = _idiomaService.ObtenerTexto("Desactivar", _idioma);
            btnLimpiar.Text = _idiomaService.ObtenerTexto("Limpiar", _idioma);
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);

            lblListaClientes.Text =
                _idiomaService.ObtenerTexto("ListaClientes", _idioma);
        }

        /// <summary>
        /// Obtiene un texto traducido según el idioma del formulario.
        /// </summary>
        /// <param name="clave">Clave de traducción.</param>
        /// <returns>Texto correspondiente al idioma seleccionado.</returns>
        private string T(string clave)
        {
            return _idiomaService.ObtenerTexto(clave, _idioma);
        }

        /// <summary>
        /// Traduce los encabezados de las columnas de la tabla de clientes.
        /// </summary>
        private void TraducirColumnas()
        {
            if (dgvClientes.Columns.Count == 0)
                return;

            dgvClientes.Columns["IdCliente"]!.HeaderText =
                _idioma == "en" ? "Customer ID" : "ID cliente";

            dgvClientes.Columns["Nombre"]!.HeaderText =
                _idioma == "en" ? "First name" : "Nombre";

            dgvClientes.Columns["Apellidos"]!.HeaderText =
                _idioma == "en" ? "Last name" : "Apellidos";

            dgvClientes.Columns["Telefono"]!.HeaderText =
                _idioma == "en" ? "Phone" : "Teléfono";

            dgvClientes.Columns["Correo"]!.HeaderText =
                _idioma == "en" ? "Email" : "Correo electrónico";

            dgvClientes.Columns["Direccion"]!.HeaderText =
                _idioma == "en" ? "Address" : "Dirección";

            dgvClientes.Columns["FechaRegistro"]!.HeaderText =
                _idioma == "en" ? "Registration date" : "Fecha de registro";

            dgvClientes.Columns["Activo"]!.HeaderText =
                _idioma == "en" ? "Active" : "Activo";
        }

        private void ConfigurarTabla()
        {
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.RowHeadersVisible = false;
        }

        /// <summary>
        /// Carga los clientes registrados y actualiza los encabezados de la tabla.
        /// </summary>
        private void CargarClientes()
        {
            List<Cliente> clientes = _clienteRepository.ObtenerTodos();

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = clientes;

            TraducirColumnas();
        }

        /// <summary>
        /// Carga los datos del cliente seleccionado en los campos del formulario.
        /// </summary>
        private void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

            _idClienteSeleccionado = Convert.ToInt32(
                fila.Cells["IdCliente"].Value);

            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtApellidos.Text = fila.Cells["Apellidos"].Value?.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value?.ToString();
            txtDireccion.Text = fila.Cells["Direccion"].Value?.ToString();
        }

        /// <summary>
        /// Limpia los campos del formulario.
        /// </summary>
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();

            _idClienteSeleccionado = null;

            dgvClientes.ClearSelection();
        }

        /// <summary>
        /// Limpia los campos al presionar el botón.
        /// </summary>
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Registra un nuevo cliente en la base de datos.
        /// </summary>
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show(
                    T("Obligatorios"),
                    T("Validacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Cliente cliente = new Cliente
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(txtCorreo.Text)
                        ? null : txtCorreo.Text.Trim(),
                    Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text)
                        ? null : txtDireccion.Text.Trim()
                };

                int idCliente = _clienteRepository.Agregar(cliente);

                MessageBox.Show(
                    string.Format(T("ClienteRegistrado"), idCliente),
                    T("RegistroExitoso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorRegistrar"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza los datos del cliente seleccionado.
        /// </summary>
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (_idClienteSeleccionado == null)
            {
                MessageBox.Show(T("SeleccionarCliente"),
                    T("Aviso"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Nombre, apellidos y teléfono son obligatorios.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cliente cliente = new Cliente
                {
                    IdCliente = _idClienteSeleccionado.Value,
                    Nombre = txtNombre.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(txtCorreo.Text)
                        ? null : txtCorreo.Text.Trim(),
                    Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text)
                        ? null : txtDireccion.Text.Trim()
                };

                bool actualizado = _clienteRepository.Actualizar(cliente);

                if (actualizado)
                {
                    MessageBox.Show(T("ClienteActualizado"),
                        T("Exito"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarClientes();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(T("ClienteNoEncontrado"),
                        T("Aviso"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorActualizar"), ex.Message),
                    T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Desactiva al cliente seleccionado.
        /// </summary>
        private void btnDesactivar_Click(object? sender, EventArgs e)
        {
            if (_idClienteSeleccionado == null)
            {
                MessageBox.Show("Selecciona un cliente de la tabla.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                T("PreguntaDesactivar"),
                T("ConfirmarDesactivacion"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                bool desactivado = _clienteRepository.Desactivar(
                    _idClienteSeleccionado.Value);

                if (desactivado)
                {
                    MessageBox.Show(T("ClienteDesactivado"),
                        T("Exito"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorDesactivar"), ex.Message),
                    T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Busca clientes según el texto introducido.
        /// </summary>
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            string criterio = txtBuscar.Text.Trim();

            try
            {
                if (string.IsNullOrWhiteSpace(criterio))
                {
                    CargarClientes();
                    return;
                }

                List<Cliente> clientes = _clienteRepository.Buscar(criterio);

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = clientes;
                TraducirColumnas();

                if (clientes.Count == 0)
                {
                    MessageBox.Show(
                        T("NoClientes"),
                        T("Busqueda"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorBuscar"), ex.Message),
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
