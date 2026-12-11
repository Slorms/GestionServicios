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
    public partial class FrmRefacciones : Form
    {
        private readonly IdiomaService _idiomaService;
        private readonly string _idioma;
        private readonly RefaccionRepository _refaccionRepository;
        private int _idRefaccionSeleccionada = 0;

        /// <summary>
        /// Inicializa el formulario de gestión de refacciones.
        /// </summary>
        /// <param name="databaseConnection">Conexión a la base de datos.</param>
        public FrmRefacciones(DatabaseConnection databaseConnection)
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

            _refaccionRepository = new RefaccionRepository(databaseConnection);

            ConfigurarTabla();
            CargarRefacciones();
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
            Text = T("TituloRefacciones");
            lblTitulo.Text = T("TituloRefacciones");
            lblSubtitulo.Text = T("SubtituloRefacciones");

            lblBuscar.Text = T("BuscarRefaccion");

            grpDatosRefaccion.Text = T("DatosRefaccion");

            lblCodigo.Text = T("CodigoRefaccion");
            lblNombre.Text = T("NombreRefaccion");
            lblPrecio.Text = T("PrecioRefaccion");
            lblStock.Text = T("StockRefaccion");
            lblDescripcion.Text = T("Descripcion");

            btnBuscar.Text = T("Buscar");
            btnGuardar.Text = T("Guardar");
            btnActualizar.Text = T("Actualizar");
            btnDesactivar.Text = T("Desactivar");
            btnLimpiar.Text = T("Limpiar");
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);

            lblListaRefacciones.Text = T("ListaRefacciones");
        }

        /// <summary>
        /// Configura las columnas y propiedades de la tabla de refacciones.
        /// </summary>
        private void ConfigurarTabla()
        {
            dgvRefacciones.AutoGenerateColumns = false;
            dgvRefacciones.Columns.Clear();

            dgvRefacciones.ReadOnly = true;
            dgvRefacciones.AllowUserToAddRows = false;
            dgvRefacciones.AllowUserToDeleteRows = false;
            dgvRefacciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRefacciones.MultiSelect = false;
            dgvRefacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRefacciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdRefaccion",
                HeaderText = T("ColumnaID"),
                DataPropertyName = "IdRefaccion",
                FillWeight = 40
            });

            dgvRefacciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Codigo",
                HeaderText = T("ColumnaCodigo"),
                DataPropertyName = "Codigo",
                FillWeight = 70
            });

            dgvRefacciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = T("ColumnaNombreRefaccion"),
                DataPropertyName = "Nombre",
                FillWeight = 110
            });

            dgvRefacciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Precio",
                HeaderText = T("ColumnaPrecio"),
                DataPropertyName = "Precio",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "C2"
                },
                FillWeight = 65
            });

            dgvRefacciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Stock",
                HeaderText = T("ColumnaStock"),
                DataPropertyName = "Stock",
                FillWeight = 60
            });

            dgvRefacciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = T("ColumnaDescripcion"),
                DataPropertyName = "Descripcion",
                FillWeight = 130
            });

            dgvRefacciones.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Activo",
                HeaderText = T("ColumnaActivo"),
                DataPropertyName = "Activo",
                FillWeight = 45
            });
        }
        /// <summary>
        /// Consulta las refacciones y actualiza la tabla del formulario.
        /// </summary>
        private void CargarRefacciones()
        {
            try
            {
                List<Refaccion> refacciones =
                    _refaccionRepository.ObtenerTodos();

                dgvRefacciones.DataSource = null;
                dgvRefacciones.DataSource = refacciones;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarRefacciones"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los datos de la refacción seleccionada en los controles.
        /// </summary>
        private void dgvRefacciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Refaccion? refaccion = dgvRefacciones.Rows[e.RowIndex].DataBoundItem as Refaccion;

            if (refaccion == null)
            {
                return;
            }

            _idRefaccionSeleccionada = refaccion.IdRefaccion;

            txtCodigo.Text = refaccion.Codigo;
            txtNombre.Text = refaccion.Nombre;
            txtPrecio.Text = refaccion.Precio.ToString("0.00");
            nudStock.Value = Math.Max(
                nudStock.Minimum,
                Math.Min(nudStock.Maximum, refaccion.Stock));

            txtDescripcion.Text = refaccion.Descripcion;
        }

        /// <summary>
        /// Busca refacciones por código, nombre o descripción.
        /// </summary>
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string texto = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(texto))
                {
                    CargarRefacciones();
                    return;
                }

                List<Refaccion> resultados = _refaccionRepository.Buscar(texto);

                dgvRefacciones.DataSource = null;
                dgvRefacciones.DataSource = resultados;

                if (resultados.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron refacciones con ese criterio.",
                        "Sin resultados",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar refacciones: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia los campos del formulario y elimina la selección actual.
        /// </summary>
        private void LimpiarCampos()
        {
            _idRefaccionSeleccionada = 0;

            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtDescripcion.Clear();

            nudStock.Value = 0;

            dgvRefacciones.ClearSelection();

            txtCodigo.Focus();
        }

        /// <summary>
        /// Verifica que los datos obligatorios de la refacción sean válidos.
        /// </summary>
        /// <returns>True si los datos son válidos; de lo contrario, false.</returns>
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show(
                    T("CodigoRefaccionObligatorio"),
                    T("Validacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCodigo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    T("NombreRefaccionObligatorio"),
                    T("Validacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombre.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) ||
                precio <= 0)
            {
                MessageBox.Show(
                    T("PrecioRefaccionInvalido"),
                    T("DatoInvalido"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPrecio.Focus();
                return false;
            }

            if (nudStock.Value < 0)
            {
                MessageBox.Show(
                    T("StockRefaccionNegativo"),
                    T("Validacion"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nudStock.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Valida y registra una nueva refacción en el inventario.
        /// </summary>
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                List<Refaccion> refacciones =
                    _refaccionRepository.ObtenerTodos();

                bool codigoExiste = refacciones.Exists(r =>
                    string.Equals(
                        r.Codigo.Trim(),
                        txtCodigo.Text.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (codigoExiste)
                {
                    MessageBox.Show(
                        T("CodigoRefaccionDuplicado"),
                        T("TituloCodigoDuplicado"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                Refaccion refaccion = new Refaccion
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Precio = decimal.Parse(txtPrecio.Text),
                    Stock = (int)nudStock.Value,
                    Activo = true
                };

                _refaccionRepository.Agregar(refaccion);

                MessageBox.Show(
                    T("RefaccionRegistrada"),
                    T("RegistroExitoso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarRefacciones();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorRegistrarRefaccion"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza los datos de la refacción seleccionada.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (_idRefaccionSeleccionada == 0)
            {
                MessageBox.Show(
                    T("SeleccionarRefaccion"),
                    T("Aviso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                List<Refaccion> refacciones =
                    _refaccionRepository.ObtenerTodos();

                bool codigoExiste = refacciones.Exists(r =>
                    r.IdRefaccion != _idRefaccionSeleccionada &&
                    string.Equals(
                        r.Codigo.Trim(),
                        txtCodigo.Text.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (codigoExiste)
                {
                    MessageBox.Show(
                        T("CodigoRefaccionEnUso"),
                        T("TituloCodigoDuplicado"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                Refaccion refaccion = new Refaccion
                {
                    IdRefaccion = _idRefaccionSeleccionada,
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Precio = decimal.Parse(txtPrecio.Text),
                    Stock = (int)nudStock.Value,
                    Activo = true
                };

                _refaccionRepository.Actualizar(refaccion);

                MessageBox.Show(
                    T("RefaccionActualizada"),
                    T("ActualizacionExitosa"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarRefacciones();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorActualizarRefaccion"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Desactiva la refacción seleccionada sin eliminarla de la base de datos.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnDesactivar_Click(object? sender, EventArgs e)
        {
            if (_idRefaccionSeleccionada == 0)
            {
                MessageBox.Show(
                    T("SeleccionarRefaccion"),
                    T("Aviso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult resultado = MessageBox.Show(
                T("PreguntaDesactivarRefaccion"),
                T("ConfirmarDesactivacion"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _refaccionRepository.Desactivar(_idRefaccionSeleccionada);

                MessageBox.Show(
                    T("RefaccionDesactivada"),
                    T("OperacionExitosa"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarRefacciones();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorDesactivarRefaccion"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Ejecuta la limpieza de los campos del formulario.
        /// </summary>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
