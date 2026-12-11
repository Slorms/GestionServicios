using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Domain.Enums;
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
    public partial class FrmActualizarEstado : Form
    {
        /// <summary>
        /// Servicio encargado de proporcionar las traducciones.
        /// </summary>
        private readonly IdiomaService _idiomaService;

        /// <summary>
        /// Idioma configurado para el formulario.
        /// </summary>
        private readonly string _idioma;
        private readonly int _idOrdenServicio;
        private readonly EstadoOrdenServicio _estadoActual;
        private readonly OrdenServicioRepository _ordenRepository;

        /// <summary>
        /// Inicializa el formulario con la orden y su estado actual.
        /// </summary>
        /// <param name="idOrdenServicio">Identificador de la orden.</param>
        /// <param name="estadoActual">Estado actual de la orden.</param>
        public FrmActualizarEstado(DatabaseConnection databaseConnection, int idOrdenServicio, EstadoOrdenServicio estadoActual)
        {
            InitializeComponent();

            _ordenRepository = new OrdenServicioRepository(databaseConnection);
            _idOrdenServicio = idOrdenServicio;
            _estadoActual = estadoActual;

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
            ConfigurarFormulario();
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
            Text = T("TituloActualizarEstado");
            lblTitulo.Text = T("TituloActualizarEstado");
            lblEstado.Text = T("NuevoEstadoOrden");
            btnGuardar.Text = T("GuardarCambiosEstado");
            btnCancelar.Text = T("CancelarActualizarEstado");
        }

        /// <summary>
        /// Configura los datos iniciales y las transiciones permitidas.
        /// </summary>
        private void ConfigurarFormulario()
        {
            lblNumeroOrden.Text = string.Format(
                T("OrdenSeleccionadaEstado"),
                _idOrdenServicio);

            cmbEstado.Items.Clear();

            List<KeyValuePair<string, EstadoOrdenServicio>> estados =
                new List<KeyValuePair<string, EstadoOrdenServicio>>();

            if (_estadoActual == EstadoOrdenServicio.Pendiente)
            {
                estados.Add(new KeyValuePair<string, EstadoOrdenServicio>(
                    T("EstadoEnProceso"),
                    EstadoOrdenServicio.EnProceso));

                estados.Add(new KeyValuePair<string, EstadoOrdenServicio>(
                    T("EstadoCancelada"),
                    EstadoOrdenServicio.Cancelada));
            }
            else if (_estadoActual == EstadoOrdenServicio.EnProceso)
            {
                estados.Add(new KeyValuePair<string, EstadoOrdenServicio>(
                    T("EstadoFinalizada"),
                    EstadoOrdenServicio.Finalizada));

                estados.Add(new KeyValuePair<string, EstadoOrdenServicio>(
                    T("EstadoCancelada"),
                    EstadoOrdenServicio.Cancelada));
            }

            cmbEstado.DisplayMember = "Key";
            cmbEstado.ValueMember = "Value";
            cmbEstado.DataSource = estados;

            if (estados.Count > 0)
            {
                cmbEstado.SelectedIndex = 0;
            }
            else
            {
                cmbEstado.Enabled = false;
                btnGuardar.Enabled = false;

                MessageBox.Show(
                    T("OrdenEstadoFinalNoModificable"),
                    T("TituloOrdenFinalizada"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Guarda el nuevo estado de la orden en SQL Server.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (cmbEstado.SelectedValue == null)
            {
                MessageBox.Show(
                    T("SeleccionarNuevoEstado"),
                    T("TituloEstadoRequerido"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                EstadoOrdenServicio nuevoEstado =
                    (EstadoOrdenServicio)cmbEstado.SelectedValue;

                _ordenRepository.ActualizarEstado(
                    _idOrdenServicio,
                    nuevoEstado);

                MessageBox.Show(
                    T("EstadoOrdenActualizado"),
                    T("TituloActualizacionExitosa"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(
                        T("ErrorActualizarEstadoOrden"),
                        ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Cancela la operación y cierra el formulario.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Obtiene el estado seleccionado por el usuario.
        /// </summary>
        public EstadoOrdenServicio EstadoSeleccionado
        {
            get
            {
                return (EstadoOrdenServicio)cmbEstado.SelectedValue!;
            }
        }
    }
}
