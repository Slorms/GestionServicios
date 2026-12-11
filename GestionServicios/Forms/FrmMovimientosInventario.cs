using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Domain.Entities;
using GestionServicios.Domain.Enums;
using GestionServicios.Services.Configuration;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionServicios.Forms
{
    public partial class FrmMovimientosInventario : Form
    {
        private readonly IdiomaService _idiomaService;
        private readonly string _idioma;
        private readonly MovimientoInventarioRepository _movimientoRepository;
        private readonly RefaccionRepository _refaccionRepository;
        public FrmMovimientosInventario(DatabaseConnection databaseConnection)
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

            _movimientoRepository =
                new MovimientoInventarioRepository(databaseConnection);

            _refaccionRepository =
                new RefaccionRepository(databaseConnection);

            ConfigurarTabla();
            ConfigurarTiposMovimiento();
            CargarRefacciones();
            CargarMovimientos();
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
            Text = T("TituloMovimientos");
            lblTitulo.Text = T("TituloMovimientos");
            lblSubtitulo.Text = T("SubtituloMovimientos");

            grpDatosMovimiento.Text = T("DatosMovimiento");

            lblRefaccion.Text = T("RefaccionMovimiento");
            lblTipoMovimiento.Text = T("TipoMovimiento");
            lblCantidad.Text = T("CantidadMovimiento");
            lblMotivo.Text = T("MotivoMovimiento");

            btnRegistrar.Text = T("RegistrarMovimiento");
            btnLimpiar.Text = T("Limpiar");
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);

            lblHistorial.Text = T("HistorialMovimientos");
        }

        /// <summary>
        /// Configura las opciones disponibles para los movimientos de inventario
        /// según el idioma seleccionado.
        /// </summary>
        private void ConfigurarTiposMovimiento()
        {
            cmbTipoMovimiento.DropDownStyle = ComboBoxStyle.DropDownList;

            List<KeyValuePair<string, TipoMovimientoInventario>> tipos =
                new List<KeyValuePair<string, TipoMovimientoInventario>>
                {
            new KeyValuePair<string, TipoMovimientoInventario>(
                T("TipoEntrada"), TipoMovimientoInventario.Entrada),

            new KeyValuePair<string, TipoMovimientoInventario>(
                T("TipoSalida"), TipoMovimientoInventario.Salida),

            new KeyValuePair<string, TipoMovimientoInventario>(
                T("TipoAjuste"), TipoMovimientoInventario.Ajuste)
                };

            cmbTipoMovimiento.DataSource = null;
            cmbTipoMovimiento.DisplayMember = "Key";
            cmbTipoMovimiento.ValueMember = "Value";
            cmbTipoMovimiento.DataSource = tipos;

            cmbTipoMovimiento.SelectedIndex = 0;
        }

        /// <summary>
        /// Carga las refacciones activas en el selector del formulario.
        /// </summary>
        private void CargarRefacciones()
        {
            try
            {
                List<Refaccion> refacciones =
                    _refaccionRepository.ObtenerTodos();

                List<Refaccion> activas =
                    refacciones.FindAll(r => r.Activo);

                cmbRefaccion.DataSource = null;
                cmbRefaccion.DisplayMember = "Nombre";
                cmbRefaccion.ValueMember = "IdRefaccion";
                cmbRefaccion.DataSource = activas;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarRefaccionesMovimiento"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Traduce visualmente los tipos de movimiento mostrados en la tabla.
        /// No modifica los valores originales de la entidad.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos de formato de la celda.</param>
        private void dgvMovimientos_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMovimientos.Columns[e.ColumnIndex].Name != "TipoMovimiento")
            {
                return;
            }

            if (e.Value is TipoMovimientoInventario tipo)
            {
                e.Value = tipo switch
                {
                    TipoMovimientoInventario.Entrada => T("TipoEntrada"),
                    TipoMovimientoInventario.Salida => T("TipoSalida"),
                    TipoMovimientoInventario.Ajuste => T("TipoAjuste"),
                    _ => tipo.ToString()
                };

                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Configura las columnas de la tabla de movimientos.
        /// </summary>
        private void ConfigurarTabla()
        {
            dgvMovimientos.AutoGenerateColumns = false;
            dgvMovimientos.Columns.Clear();

            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.MultiSelect = false;
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdMovimiento",
                HeaderText = T("ColumnaID"),
                DataPropertyName = "IdMovimiento",
                FillWeight = 40
            });

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdRefaccion",
                HeaderText = T("ColumnaIdRefaccion"),
                DataPropertyName = "IdRefaccion",
                FillWeight = 65
            });

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TipoMovimiento",
                HeaderText = T("ColumnaTipoMovimiento"),
                DataPropertyName = "TipoMovimiento",
                FillWeight = 100
            });

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = T("ColumnaCantidad"),
                DataPropertyName = "Cantidad",
                FillWeight = 60
            });

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Motivo",
                HeaderText = T("ColumnaMotivo"),
                DataPropertyName = "Motivo",
                FillWeight = 130
            });

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FechaMovimiento",
                HeaderText = T("ColumnaFecha"),
                DataPropertyName = "FechaMovimiento",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy HH:mm"
                },
                FillWeight = 100
            });
            dgvMovimientos.CellFormatting += dgvMovimientos_CellFormatting;
        }

        /// <summary>
        /// Consulta y muestra el historial de movimientos de inventario.
        /// </summary>
        private void CargarMovimientos()
        {
            try
            {
                List<MovimientoInventario> movimientos =
                    _movimientoRepository.ObtenerTodos();

                dgvMovimientos.DataSource = null;
                dgvMovimientos.DataSource = movimientos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorCargarMovimientos"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia los campos del formulario de movimientos.
        /// </summary>
        private void LimpiarCampos()
        {
            if (cmbRefaccion.Items.Count > 0)
            {
                cmbRefaccion.SelectedIndex = 0;
            }

            cmbTipoMovimiento.SelectedIndex = 0;
            nudCantidad.Value = 1;
            txtMotivo.Clear();

            txtMotivo.Focus();
        }

        /// <summary>
        /// Registra un movimiento de inventario y actualiza las existencias.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (cmbRefaccion.SelectedValue == null)
            {
                MessageBox.Show(
                    T("SeleccionarRefaccionMovimiento"),
                    T("Aviso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbTipoMovimiento.SelectedValue is not TipoMovimientoInventario tipoMovimiento)
            {
                MessageBox.Show(
                    T("SeleccionarTipoMovimiento"),
                    T("Aviso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show(
                    T("IngresarMotivoMovimiento"),
                    T("Aviso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMotivo.Focus();
                return;
            }

            try
            {
                MovimientoInventario movimiento = new MovimientoInventario
                {
                    IdRefaccion = Convert.ToInt32(cmbRefaccion.SelectedValue),
                    TipoMovimiento = tipoMovimiento,
                    Cantidad = (int)nudCantidad.Value,
                    Motivo = txtMotivo.Text.Trim(),
                    FechaMovimiento = DateTime.Now,
                    IdOrdenServicio = null
                };

                _movimientoRepository.RegistrarMovimiento(movimiento);

                MessageBox.Show(
                    T("MovimientoRegistrado"),
                    T("OperacionExitosa"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarMovimientos();
                CargarRefacciones();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("ErrorRegistrarMovimiento"), ex.Message),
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
