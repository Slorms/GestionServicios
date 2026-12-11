using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Domain.Entities;
using GestionServicios.Services.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GestionServicios.Forms
{
    public partial class FrmEquipos : Form
    {
        /// <summary>
        /// Servicio encargado de administrar las traducciones.
        /// </summary>
        private readonly IdiomaService _idiomaService;

        /// <summary>
        /// Código del idioma configurado para el formulario.
        /// </summary>
        private readonly string _idioma;
        private readonly EquipoRepository _equipoRepository;
        private readonly ClienteRepository _clienteRepository;
        private int? _idEquipoSeleccionado;

        public FrmEquipos(DatabaseConnection databaseConnection)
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

            _equipoRepository = new EquipoRepository(databaseConnection);
            _clienteRepository = new ClienteRepository(databaseConnection);

            ConfigurarTabla();
            CargarClientes();
            CargarTiposEquipo();
            CargarEquipos();
        }
        /// <summary>
        /// Obtiene un texto traducido según el idioma configurado.
        /// </summary>
        /// <param name="clave">Clave de traducción.</param>
        /// <returns>Texto correspondiente al idioma seleccionado.</returns>
        private string T(string clave)
        {
            return _idiomaService.ObtenerTexto(clave, _idioma);
        }

        /// <summary>
        /// Aplica las traducciones a los controles del formulario.
        /// </summary>
        private void AplicarIdioma()
        {
            Text = T("TituloEquipos");

            lblTitulo.Text = T("TituloEquipos");
            lblSubtitulo.Text = T("SubtituloEquipos");
            lblBuscar.Text = T("BuscarEquipo");

            grpDatosEquipo.Text = T("DatosEquipo");

            lblCliente.Text = T("Cliente");
            lblTipoEquipo.Text = T("TipoEquipo");
            lblMarca.Text = T("Marca");
            lblModelo.Text = T("Modelo");
            lblNumeroSerie.Text = T("NumeroSerie");
            lblDescripcion.Text = T("Descripcion");

            btnBuscar.Text = T("Buscar");
            btnGuardar.Text = T("Guardar");
            btnActualizar.Text = T("Actualizar");
            btnDesactivar.Text = T("Desactivar");
            btnLimpiar.Text = T("Limpiar");
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);

            lblListaEquipos.Text = T("ListaEquipos");
        }
        /// <summary>
        /// Configura las propiedades visuales y las columnas de la tabla de equipos.
        /// </summary>
        private void ConfigurarTabla()
        {
            dgvEquipos.AutoGenerateColumns = false;
            dgvEquipos.ReadOnly = true;
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.MultiSelect = false;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.RowHeadersVisible = false;

            dgvEquipos.Columns.Clear();

            dgvEquipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdEquipo",
                HeaderText = T("ColumnaID"),
                Name = "colIdEquipo",
                FillWeight = 40
            });

            dgvEquipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreCliente",
                HeaderText = T("ColumnaCliente"),
                Name = "colCliente",
                FillWeight = 100
            });

            dgvEquipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TipoEquipo",
                HeaderText = T("ColumnaTipo"),
                Name = "colTipoEquipo",
                FillWeight = 70
            });

            dgvEquipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Marca",
                HeaderText = T("ColumnaMarca"),
                Name = "colMarca",
                FillWeight = 70
            });

            dgvEquipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Modelo",
                HeaderText = T("ColumnaModelo"),
                Name = "colModelo",
                FillWeight = 90
            });

            dgvEquipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NumeroSerie",
                HeaderText = T("ColumnaNumeroSerie"),
                Name = "colNumeroSerie",
                FillWeight = 100
            });

            dgvEquipos.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Activo",
                HeaderText = T("ColumnaActivo"),
                Name = "colActivo",
                FillWeight = 45
            });
        }

        /// <summary>
        /// Carga los clientes activos en el ComboBox.
        /// </summary>
        private void CargarClientes()
        {
            List<Cliente> clientes = _clienteRepository
                .ObtenerTodos()
                .Where(c => c.Activo)
                .ToList();

            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";
            cmbCliente.SelectedIndex = -1;
        }

        /// <summary>
        /// Carga las categorías de equipos con nombres según el idioma.
        /// Conserva los valores originales para almacenarlos en la base de datos.
        /// </summary>
        private void CargarTiposEquipo()
        {
            cmbTipoEquipo.DataSource = null;

            cmbTipoEquipo.DisplayMember = "Key";
            cmbTipoEquipo.ValueMember = "Value";

            cmbTipoEquipo.DataSource =
                new List<KeyValuePair<string, string>>
                {
            new(T("TipoLaptop"), "Laptop"),
            new(T("TipoDesktop"), "Desktop"),
            new(T("TipoImpresora"), "Impresora"),
            new(T("TipoTablet"), "Tablet"),
            new(T("TipoServidor"), "Servidor"),
            new(T("TipoOtro"), "Otro")
                };

            cmbTipoEquipo.SelectedIndex = -1;
        }

        /// <summary>
        /// Consulta y muestra los equipos registrados en la tabla.
        /// </summary>
        private void CargarEquipos()
        {
            List<Equipo> equipos = _equipoRepository.ObtenerTodos();

            dgvEquipos.DataSource = null;
            dgvEquipos.DataSource = equipos;
        }

        /// <summary>
        /// Registra un nuevo equipo utilizando los datos capturados en el formulario.
        /// </summary>
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedIndex == -1)
            {
                MessageBox.Show(
                    T("SeleccionarClienteEquipo"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbTipoEquipo.SelectedIndex == -1)
            {
                MessageBox.Show(
                    T("SeleccionarTipoEquipo"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show(
                    T("MarcaModeloObligatorios"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Equipo equipo = new Equipo
                {
                    IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                    TipoEquipo = cmbTipoEquipo.SelectedValue!.ToString()!,
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    NumeroSerie = string.IsNullOrWhiteSpace(txtNumeroSerie.Text)
                        ? null
                        : txtNumeroSerie.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                        ? null
                        : txtDescripcion.Text.Trim()
                };

                int idEquipo = _equipoRepository.Agregar(equipo);

                MessageBox.Show(
                    string.Format(T("EquipoRegistrado"), idEquipo),
                    T("RegistroExitoso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarEquipos();

                cmbCliente.SelectedIndex = -1;
                cmbTipoEquipo.SelectedIndex = -1;
                txtMarca.Clear();
                txtModelo.Clear();
                txtNumeroSerie.Clear();
                txtDescripcion.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorRegistrarEquipo"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza los datos del equipo seleccionado.
        /// </summary>
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (_idEquipoSeleccionado == null)
            {
                MessageBox.Show(
                    T("SeleccionarEquipo"),
                    T("EquipoNoSeleccionado"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbCliente.SelectedIndex == -1 ||
                cmbTipoEquipo.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show(
                    T("CompletarObligatorios"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Equipo equipo = new Equipo
                {
                    IdEquipo = _idEquipoSeleccionado.Value,
                    IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                    TipoEquipo = cmbTipoEquipo.SelectedValue!.ToString()!,
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    NumeroSerie = string.IsNullOrWhiteSpace(txtNumeroSerie.Text)
                        ? null
                        : txtNumeroSerie.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                        ? null
                        : txtDescripcion.Text.Trim()
                };

                bool actualizado = _equipoRepository.Actualizar(equipo);

                if (actualizado)
                {
                    MessageBox.Show(
                        T("EquipoActualizado"),
                        T("ActualizacionExitosa"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarEquipos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(
                        T("EquipoNoEncontradoActualizar"),
                        T("OperacionNoRealizada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorActualizarEquipo"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Desactiva el equipo seleccionado sin eliminarlo de la base de datos.
        /// </summary>
        private void btnDesactivar_Click(object? sender, EventArgs e)
        {
            if (_idEquipoSeleccionado == null)
            {
                MessageBox.Show(
                    T("SeleccionarEquipo"),
                    T("EquipoNoSeleccionado"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                T("PreguntaDesactivarEquipo"),
                T("ConfirmarDesactivacionEquipo"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool desactivado = _equipoRepository.Desactivar(
                    _idEquipoSeleccionado.Value);

                if (desactivado)
                {
                    MessageBox.Show(
                        T("EquipoDesactivado"),
                        T("OperacionExitosa"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarEquipos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(
                        T("NoDesactivarEquipo"),
                        T("OperacionNoRealizada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorDesactivarEquipo"), ex.Message),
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
            _idEquipoSeleccionado = null;

            cmbCliente.SelectedIndex = -1;
            cmbTipoEquipo.SelectedIndex = -1;

            txtMarca.Clear();
            txtModelo.Clear();
            txtNumeroSerie.Clear();
            txtDescripcion.Clear();

            dgvEquipos.ClearSelection();
        }

        /// <summary>
        /// Limpia los campos de captura del formulario.
        /// </summary>
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Busca equipos según el criterio introducido por el usuario.
        /// </summary>
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            try
            {
                string criterio = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(criterio))
                {
                    CargarEquipos();
                    return;
                }

                List<Equipo> equipos = _equipoRepository.Buscar(criterio);

                dgvEquipos.DataSource = null;
                dgvEquipos.DataSource = equipos;

                if (equipos.Count == 0)
                {
                    MessageBox.Show(
                        T("NoEquiposEncontrados"),
                        T("SinResultados"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorBuscarEquipos"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los datos del equipo seleccionado en los controles del formulario.
        /// </summary>
        private void dgvEquipos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (dgvEquipos.Rows[e.RowIndex].DataBoundItem is not Equipo equipo)
            {
                return;
            }

            _idEquipoSeleccionado = equipo.IdEquipo;

            cmbCliente.SelectedValue = equipo.IdCliente;
            cmbTipoEquipo.SelectedValue = equipo.TipoEquipo;

            txtMarca.Text = equipo.Marca;
            txtModelo.Text = equipo.Modelo;
            txtNumeroSerie.Text = equipo.NumeroSerie ?? string.Empty;
            txtDescripcion.Text = equipo.Descripcion ?? string.Empty;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
