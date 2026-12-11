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
    public partial class FrmTecnicos : Form
    {
        /// <summary>
        /// Servicio encargado de administrar las traducciones.
        /// </summary>
        private readonly IdiomaService _idiomaService;

        /// <summary>
        /// Código del idioma configurado para el formulario.
        /// </summary>
        private readonly string _idioma;

        private readonly TecnicoRepository _tecnicoRepository;
        private int? _idTecnicoSeleccionado;

        /// Inicializa el formulario y configura el repositorio de técnicos.
        /// </summary>
        /// <param name="databaseConnection">Conexión a la base de datos.</param>
        public FrmTecnicos(DatabaseConnection databaseConnection)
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

            _tecnicoRepository = new TecnicoRepository(databaseConnection);

            ConfigurarTabla();
            CargarTecnicos();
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
            Text = T("TituloTecnicos");

            lblTitulo.Text = T("TituloTecnicos");
            lblSubtitulo.Text = T("SubtituloTecnicos");
            lblBuscar.Text = T("BuscarTecnico");

            grpDatosTecnico.Text = T("DatosTecnico");

            lblNombre.Text = T("Nombre");
            lblApellidos.Text = T("Apellidos");
            lblTelefono.Text = T("Telefono");
            lblCorreo.Text = T("Correo");
            lblEspecialidad.Text = T("Especialidad");

            btnBuscar.Text = T("Buscar");
            btnGuardar.Text = T("Guardar");
            btnActualizar.Text = T("Actualizar");
            btnDesactivar.Text = T("Desactivar");
            btnLimpiar.Text = T("Limpiar");
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);

            lblListaTecnicos.Text = T("ListaTecnicos");
        }

        /// <summary>
        /// Traduce los encabezados de las columnas de la tabla de técnicos.
        /// </summary>
        private void TraducirColumnas()
        {
            if (dgvTecnicos.Columns.Count == 0)
            {
                return;
            }

            dgvTecnicos.Columns["IdTecnico"]!.HeaderText = T("ColumnaID");
            dgvTecnicos.Columns["Nombre"]!.HeaderText = T("ColumnaNombre");
            dgvTecnicos.Columns["Apellidos"]!.HeaderText = T("ColumnaApellidos");
            dgvTecnicos.Columns["Telefono"]!.HeaderText = T("ColumnaTelefono");
            dgvTecnicos.Columns["Correo"]!.HeaderText = T("ColumnaCorreo");
            dgvTecnicos.Columns["Especialidad"]!.HeaderText = T("ColumnaEspecialidad");
            dgvTecnicos.Columns["FechaContratacion"]!.HeaderText = T("ColumnaFechaContratacion");
            dgvTecnicos.Columns["Activo"]!.HeaderText = T("ColumnaActivo");
        }

        /// <summary>
        /// Configura las propiedades visuales de la tabla de técnicos.
        /// </summary>
        private void ConfigurarTabla()
        {
            dgvTecnicos.AutoGenerateColumns = true;
            dgvTecnicos.ReadOnly = true;
            dgvTecnicos.AllowUserToAddRows = false;
            dgvTecnicos.AllowUserToDeleteRows = false;
            dgvTecnicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTecnicos.MultiSelect = false;
            dgvTecnicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTecnicos.RowHeadersVisible = false;
        }

        /// <summary>
        /// Consulta y muestra los técnicos registrados en la base de datos.
        /// </summary>
        private void CargarTecnicos()
        {
            List<Tecnico> tecnicos = _tecnicoRepository.ObtenerTodos();

            dgvTecnicos.DataSource = null;
            dgvTecnicos.DataSource = tecnicos;

            TraducirColumnas();
        }

        /// <summary>
        /// Limpia los controles y elimina la selección del técnico.
        /// </summary>
        private void LimpiarCampos()
        {
            _idTecnicoSeleccionado = null;

            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtEspecialidad.Clear();

            dgvTecnicos.ClearSelection();
        }

        /// <summary>
        /// Ejecuta la limpieza de los campos del formulario.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Registra un nuevo técnico en la base de datos.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                MessageBox.Show(
                    T("CompletarCamposTecnico"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Tecnico tecnico = new Tecnico
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(txtCorreo.Text)
                        ? null
                        : txtCorreo.Text.Trim(),
                    Especialidad = txtEspecialidad.Text.Trim()
                };

                int idTecnico = _tecnicoRepository.Agregar(tecnico);

                MessageBox.Show(
                    string.Format(T("TecnicoRegistrado"), idTecnico),
                    T("RegistroExitoso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarTecnicos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorRegistrarTecnico"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza los datos del técnico seleccionado.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (_idTecnicoSeleccionado == null)
            {
                MessageBox.Show(
                    T("SeleccionarTecnico"),
                    T("TecnicoNoSeleccionado"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                MessageBox.Show(
                    T("CompletarCamposTecnico"),
                    T("DatosIncompletos"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Tecnico tecnico = new Tecnico
                {
                    IdTecnico = _idTecnicoSeleccionado.Value,
                    Nombre = txtNombre.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(txtCorreo.Text)
                        ? null
                        : txtCorreo.Text.Trim(),
                    Especialidad = txtEspecialidad.Text.Trim()
                };

                bool actualizado = _tecnicoRepository.Actualizar(tecnico);

                if (actualizado)
                {
                    MessageBox.Show(
                        T("TecnicoActualizado"),
                        T("ActualizacionExitosa"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarTecnicos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(
                        T("TecnicoNoEncontrado"),
                        T("OperacionNoRealizada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorActualizarTecnico"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Desactiva al técnico seleccionado sin eliminar su registro.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void btnDesactivar_Click(object? sender, EventArgs e)
        {
            if (_idTecnicoSeleccionado == null)
            {
                MessageBox.Show(
                    T("SeleccionarTecnico"),
                    T("TecnicoNoSeleccionado"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                T("PreguntaDesactivarTecnico"),
                T("ConfirmarDesactivacion"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool desactivado = _tecnicoRepository.Desactivar(
                    _idTecnicoSeleccionado.Value);

                if (desactivado)
                {
                    MessageBox.Show(
                        T("TecnicoDesactivado"),
                        T("OperacionExitosa"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarTecnicos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(
                        T("NoDesactivarTecnico"),
                        T("OperacionNoRealizada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorDesactivarTecnico"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Busca técnicos por nombre, apellidos, teléfono o especialidad.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            try
            {
                string criterio = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(criterio))
                {
                    CargarTecnicos();
                    LimpiarCampos();
                    return;
                }

                List<Tecnico> tecnicos = _tecnicoRepository.Buscar(criterio);

                dgvTecnicos.DataSource = null;
                dgvTecnicos.DataSource = tecnicos;

                LimpiarCampos();

                if (tecnicos.Count == 0)
                {
                    MessageBox.Show(
                        T("NoTecnicosEncontrados"),
                        T("SinResultados"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorBuscarTecnicos"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los datos del técnico seleccionado en los controles.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void dgvTecnicos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (dgvTecnicos.Rows[e.RowIndex].DataBoundItem is not Tecnico tecnico)
            {
                return;
            }

            _idTecnicoSeleccionado = tecnico.IdTecnico;

            txtNombre.Text = tecnico.Nombre;
            txtApellidos.Text = tecnico.Apellidos;
            txtTelefono.Text = tecnico.Telefono;
            txtCorreo.Text = tecnico.Correo ?? string.Empty;
            txtEspecialidad.Text = tecnico.Especialidad;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
