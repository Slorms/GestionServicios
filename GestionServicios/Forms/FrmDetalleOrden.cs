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
    public partial class FrmDetalleOrden : Form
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
        private readonly int _idOrdenServicio;
        public FrmDetalleOrden(DatabaseConnection databaseConnection, int idOrdenServicio)
        {
            InitializeComponent();

            _ordenRepository = new OrdenServicioRepository(databaseConnection);
            _idOrdenServicio = idOrdenServicio;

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

            CargarInformacionGeneral();
            CargarDetalles();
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
            Text = T("TituloDetalleOrden");
            lblTitulo.Text = T("TituloDetalleOrden");
            lblSubtitulo.Text = T("SubtituloDetalleOrden");

            lblNumeroTitulo.Text = T("NumeroOrdenDetalle");
            lblClienteTitulo.Text = T("ClienteDetalle");
            lblEquipoTitulo.Text = T("EquipoDetalle");
            lblTecnicoTitulo.Text = T("TecnicoDetalle");
            lblEstadoTitulo.Text = T("EstadoDetalle");

            lblConceptos.Text = T("ConceptosDetalle");

            lblSubtotalTitulo.Text = T("SubtotalDetalle");
            lblImpuestoTitulo.Text = T("ImpuestoDetalle");
            lblTotalTitulo.Text = T("TotalDetalle");

            btnCerrar.Text = T("CerrarFormulario");
        }

        /// <summary>
        /// Consulta y muestra la información general de la orden.
        /// </summary>
        private void CargarInformacionGeneral()
        {
            try
            {
                DataTable tabla =
                    _ordenRepository.ObtenerDatosGeneralesConsulta(
                        _idOrdenServicio);

                if (tabla.Rows.Count == 0)
                {
                    MessageBox.Show(
                        T("OrdenDetalleNoEncontrada"),
                        T("TituloOrdenDetalleNoEncontrada"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                DataRow fila = tabla.Rows[0];

                lblNumeroOrden.Text = fila["IdOrdenServicio"].ToString();
                lblCliente.Text = fila["Cliente"].ToString();
                lblEquipo.Text = fila["Equipo"].ToString();
                lblTecnico.Text = fila["Tecnico"].ToString();

                string estadoTexto =
                    fila["Estado"].ToString() ?? "";

                if (Enum.TryParse(
                    estadoTexto,
                    out EstadoOrdenServicio estado))
                {
                    lblEstado.Text = estado switch
                    {
                        EstadoOrdenServicio.Pendiente => T("EstadoPendiente"),
                        EstadoOrdenServicio.EnProceso => T("EstadoEnProceso"),
                        EstadoOrdenServicio.Finalizada => T("EstadoFinalizada"),
                        EstadoOrdenServicio.Cancelada => T("EstadoCancelada"),
                        _ => estadoTexto
                    };
                }
                else
                {
                    lblEstado.Text = estadoTexto;
                }

                lblSubtotal.Text =
                    Convert.ToDecimal(fila["Subtotal"]).ToString("C2");

                lblImpuesto.Text =
                    Convert.ToDecimal(fila["Impuesto"]).ToString("C2");

                lblTotal.Text =
                    Convert.ToDecimal(fila["Total"]).ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(
                        T("ErrorCargarDetalleOrden"),
                        ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }

        /// <summary>
        /// Consulta y muestra los servicios y refacciones asociados a la orden.
        /// </summary>
        private void CargarDetalles()
        {
            try
            {
                DataTable tabla = new DataTable();

                tabla.Columns.Add("Descripcion", typeof(string));
                tabla.Columns.Add("Cantidad", typeof(int));
                tabla.Columns.Add("PrecioUnitario", typeof(decimal));
                tabla.Columns.Add("Subtotal", typeof(decimal));

                var detalles =
                    _ordenRepository.ObtenerDetalles(_idOrdenServicio);

                foreach (var detalle in detalles)
                {
                    tabla.Rows.Add(
                        detalle.Descripcion,
                        detalle.Cantidad,
                        detalle.PrecioUnitario,
                        detalle.Subtotal);
                }

                dgvDetalles.DataSource = tabla;

                dgvDetalles.Columns["Descripcion"].HeaderText =
                    T("ColumnaDescripcionDetalle");

                dgvDetalles.Columns["Cantidad"].HeaderText =
                    T("ColumnaCantidadDetalle");

                dgvDetalles.Columns["PrecioUnitario"].HeaderText =
                    T("ColumnaPrecioUnitarioDetalle");

                dgvDetalles.Columns["Subtotal"].HeaderText =
                    T("ColumnaSubtotalDetalle");

                dgvDetalles.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";
                dgvDetalles.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(
                        T("ErrorCargarConceptosOrden"),
                        ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Cierra el formulario de detalles.
        /// </summary>
        /// <param name="sender">Control que genera el evento.</param>
        /// <param name="e">Datos del evento.</param>
        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
