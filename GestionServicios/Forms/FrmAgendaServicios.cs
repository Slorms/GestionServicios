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
    public partial class FrmAgendaServicios : Form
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
        private readonly TecnicoRepository _tecnicoRepository;
        private readonly DatabaseConnection _databaseConnection;

        private DateTime _fechaSemana;
        public FrmAgendaServicios(DatabaseConnection databaseConnection)
        {
            InitializeComponent();


            _databaseConnection = databaseConnection;
            _ordenRepository = new OrdenServicioRepository(databaseConnection);
            _tecnicoRepository = new TecnicoRepository(databaseConnection);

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

            _fechaSemana = ObtenerLunes(DateTime.Today);

            ConfigurarAgenda();
            CargarTecnicos();
            ActualizarSemana();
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
            Text = T("TituloAgendaServicios");
            lblTitulo.Text = T("TituloAgendaServicios");
            lblSubtitulo.Text = T("SubtituloAgendaServicios");

            lblTecnicoFiltro.Text = T("FiltroTecnicoAgenda");
            btnHoy.Text = T("BotonHoyAgenda");

            lblPendiente.Text = $"● {T("EstadoPendiente")}";
            lblEnProceso.Text = $"● {T("EstadoEnProceso")}";
            lblFinalizada.Text = $"● {T("EstadoFinalizada")}";
            lblCancelada.Text = $"● {T("EstadoCancelada")}";
            btnCerrar.Text = _idiomaService.ObtenerTexto("CerrarFormulario", _idioma);
        }

        /// <summary>
        /// Obtiene el nombre traducido de un día de la semana.
        /// </summary>
        /// <param name="dia">Día de referencia.</param>
        /// <returns>Nombre del día traducido.</returns>
        private string ObtenerDiaTraducido(int dia)
        {
            return dia switch
            {
                0 => T("AgendaDiaLunes"),
                1 => T("AgendaDiaMartes"),
                2 => T("AgendaDiaMiercoles"),
                3 => T("AgendaDiaJueves"),
                4 => T("AgendaDiaViernes"),
                5 => T("AgendaDiaSabado"),
                6 => T("AgendaDiaDomingo"),
                _ => string.Empty
            };
        }

        /// <summary>
        /// Traduce el estado de una orden para mostrarlo en la agenda.
        /// </summary>
        /// <param name="estado">Estado original de la orden.</param>
        /// <returns>Estado traducido.</returns>
        private string ObtenerEstadoTraducido(string estado)
        {
            return estado switch
            {
                "Pendiente" => T("EstadoPendiente"),
                "EnProceso" => T("EstadoEnProceso"),
                "Finalizada" => T("EstadoFinalizada"),
                "Cancelada" => T("EstadoCancelada"),
                _ => estado
            };
        }

        /// <summary>
        /// Obtiene el lunes correspondiente a la semana de una fecha.
        /// </summary>
        /// <param name="fecha">Fecha de referencia.</param>
        /// <returns>Fecha del lunes de esa semana.</returns>
        private DateTime ObtenerLunes(DateTime fecha)
        {
            int diferencia = ((int)fecha.DayOfWeek + 6) % 7;

            return fecha.Date.AddDays(-diferencia);
        }

        /// <summary>
        /// Configura las columnas y horarios de la cuadrícula semanal.
        /// </summary>
        private void ConfigurarAgenda()
        {
            dgvAgenda.Columns.Clear();
            dgvAgenda.Rows.Clear();

            string[] diasInternos =
            {
        "Lunes", "Martes", "Miércoles", "Jueves",
        "Viernes", "Sábado", "Domingo"
    };

            for (int i = 0; i < diasInternos.Length; i++)
            {
                DataGridViewTextBoxColumn columna =
                    new DataGridViewTextBoxColumn();

                columna.Name = diasInternos[i];
                columna.HeaderText = ObtenerDiaTraducido(i);
                columna.SortMode = DataGridViewColumnSortMode.NotSortable;

                dgvAgenda.Columns.Add(columna);
            }

            dgvAgenda.RowHeadersVisible = true;
            dgvAgenda.RowHeadersWidth = 115;

            dgvAgenda.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvAgenda.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvAgenda.RowTemplate.Height = 45;

            for (int hora = 8; hora <= 18; hora++)
            {
                int fila = dgvAgenda.Rows.Add();

                dgvAgenda.Rows[fila].HeaderCell.Value =
                    $"{hora:00}:00 - {hora + 1:00}:00";
            }

            dgvAgenda.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvAgenda.DefaultCellStyle.Font =
                new Font("Segoe UI", 8, FontStyle.Regular);
        }

        /// <summary>
        /// Carga los técnicos disponibles en el filtro.
        /// </summary>
        private void CargarTecnicos()
        {
            DataTable tabla = new DataTable();

            tabla.Columns.Add("IdTecnico", typeof(int));
            tabla.Columns.Add("Nombre", typeof(string));

            tabla.Rows.Add(DBNull.Value, T("FiltroTodos"));

            var tecnicos = _tecnicoRepository.ObtenerTodos();

            foreach (Tecnico tecnico in tecnicos)
            {
                if (tecnico.Activo)
                {
                    tabla.Rows.Add(
                        tecnico.IdTecnico,
                        $"{tecnico.Nombre} {tecnico.Apellidos}");
                }
            }

            cmbTecnico.DisplayMember = "Nombre";
            cmbTecnico.ValueMember = "IdTecnico";
            cmbTecnico.DataSource = tabla;
        }

        /// <summary>
        /// Actualiza el título y la información de la semana seleccionada.
        /// </summary>
        private void ActualizarSemana()
        {
            DateTime fechaFin = _fechaSemana.AddDays(6);

            string formatoFecha =
                _idioma.StartsWith("en", StringComparison.OrdinalIgnoreCase)
                    ? "MM/dd/yyyy"
                    : "dd/MM/yyyy";

            lblSemana.Text =
                $"{_fechaSemana.ToString(formatoFecha)} - {fechaFin.ToString(formatoFecha)}";

            for (int i = 0; i < 7; i++)
            {
                DateTime fechaDia = _fechaSemana.AddDays(i);

                string formatoDia =
                    _idioma.StartsWith("en", StringComparison.OrdinalIgnoreCase)
                        ? "MM/dd"
                        : "dd/MM";

                dgvAgenda.Columns[i].HeaderText =
                    $"{ObtenerDiaTraducido(i)} {fechaDia.ToString(formatoDia)}";
            }

            CargarOrdenesAgenda();
        }


        /// <summary>
        /// Consulta y distribuye las órdenes en la cuadrícula semanal,
        /// representando todas las horas que ocupa cada servicio.
        /// </summary>
        private void CargarOrdenesAgenda()
        {
            try
            {
                dgvAgenda.Rows.Clear();

                // Reconstruir los horarios de 08:00 a 19:00.
                for (int hora = 8; hora <= 18; hora++)
                {
                    int fila = dgvAgenda.Rows.Add();

                    dgvAgenda.Rows[fila].HeaderCell.Value =
                        $"{hora:00}:00 - {hora + 1:00}:00";
                }

                // Obtener el técnico seleccionado.
                int? idTecnico = null;

                if (cmbTecnico.SelectedItem is DataRowView elementoSeleccionado)
                {
                    object valorId = elementoSeleccionado["IdTecnico"];

                    if (valorId != DBNull.Value)
                    {
                        idTecnico = Convert.ToInt32(valorId);
                    }
                }

                // Consultar las órdenes de la semana.
                DataTable ordenes = _ordenRepository.ObtenerAgenda(
                    _fechaSemana,
                    _fechaSemana.AddDays(7),
                    idTecnico);

                foreach (DataRow orden in ordenes.Rows)
                {
                    DateTime inicio =
                        Convert.ToDateTime(orden["FechaHoraInicio"]);

                    DateTime fin =
                        Convert.ToDateTime(orden["FechaHoraFin"]);

                    int idOrden = Convert.ToInt32(orden["IdOrdenServicio"]);

                    string estado = orden["Estado"].ToString() ?? "";

                    Color color = ObtenerColorEstado(estado);

                    string textoCompleto =
                        $"{string.Format(T("AgendaNumeroOrden"), idOrden)}\n" +
                        $"{orden["Cliente"]}\n" +
                        $"{orden["Tecnico"]}\n" +
                        $"{inicio:HH:mm} - {fin:HH:mm}\n" +
                        $"{ObtenerEstadoTraducido(estado)}";

                    bool primeraCelda = true;

                    // Revisar los siete días de la semana.
                    for (int dia = 0; dia < 7; dia++)
                    {
                        DateTime fechaDia = _fechaSemana.AddDays(dia);

                        // Revisar los horarios de 08:00 a 19:00.
                        for (int hora = 8; hora <= 18; hora++)
                        {
                            DateTime inicioHorario =
                                fechaDia.AddHours(hora);

                            DateTime finHorario =
                                inicioHorario.AddHours(1);

                            // Comprobar si la orden coincide con este horario.
                            bool existeCruce =
                                inicio < finHorario &&
                                fin > inicioHorario;

                            if (!existeCruce)
                            {
                                continue;
                            }

                            int fila = hora - 8;

                            DataGridViewCell celda =
                                dgvAgenda.Rows[fila].Cells[dia];

                            // Guardar los identificadores de las órdenes de esta celda.
                            if (celda.Tag is not List<int> identificadores)
                            {
                                identificadores = new List<int>();
                                celda.Tag = identificadores;
                            }

                            if (!identificadores.Contains(idOrden))
                            {
                                identificadores.Add(idOrden);
                            }

                            string textoCelda = primeraCelda
                                ? textoCompleto
                                : string.Format(T("AgendaOrdenContinua"), idOrden);

                            if (celda.Value != null)
                            {
                                celda.Value += "\n\n" + textoCelda;
                            }
                            else
                            {
                                celda.Value = textoCelda;
                                celda.Style.BackColor = color;
                            }

                            primeraCelda = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(T("AgendaErrorCargar"), ex.Message),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Obtiene el color correspondiente al estado de una orden.
        /// </summary>
        /// <param name="estado">Estado de la orden.</param>
        /// <returns>Color asociado al estado.</returns>
        private Color ObtenerColorEstado(string estado)
        {
            switch (estado)
            {
                case "Pendiente":
                    return Color.LightGoldenrodYellow;

                case "EnProceso":
                    return Color.LightBlue;

                case "Finalizada":
                    return Color.LightGreen;

                case "Cancelada":
                    return Color.MistyRose;

                default:
                    return Color.White;
            }
        }

        /// <summary>
        /// Muestra la semana anterior.
        /// </summary>
        private void btnSemanaAnterior_Click(object? sender, EventArgs e)
        {
            _fechaSemana = _fechaSemana.AddDays(-7);
            ActualizarSemana();
        }

        /// <summary>
        /// Muestra la semana siguiente.
        /// </summary>
        private void btnSemanaSiguiente_Click(object? sender, EventArgs e)
        {
            _fechaSemana = _fechaSemana.AddDays(7);
            ActualizarSemana();
        }

        /// <summary>
        /// Regresa a la semana actual.
        /// </summary>
        private void btnHoy_Click(object? sender, EventArgs e)
        {
            _fechaSemana = ObtenerLunes(DateTime.Today);
            ActualizarSemana();
        }

        /// <summary>
        /// Actualiza la agenda al seleccionar otro técnico.
        /// </summary>
        private void cmbTecnico_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (IsHandleCreated && cmbTecnico.SelectedValue != null)
            {
                CargarOrdenesAgenda();
            }
        }


        /// <summary>
        /// Abre los detalles de la orden seleccionada en la agenda.
        /// Si coinciden varias órdenes, permite elegir cuál consultar.
        /// </summary>
        private void dgvAgenda_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewCell celda =
                dgvAgenda.Rows[e.RowIndex].Cells[e.ColumnIndex];

            if (celda.Tag is not List<int> identificadores ||
                identificadores.Count == 0)
            {
                return;
            }

            int idOrden;

            if (identificadores.Count == 1)
            {
                idOrden = identificadores[0];
            }
            else
            {
                using Form selector = new Form();

                selector.Text = T("AgendaTituloSelector");
                selector.Size = new Size(300, 160);
                selector.StartPosition = FormStartPosition.CenterParent;
                selector.FormBorderStyle = FormBorderStyle.FixedDialog;
                selector.MaximizeBox = false;
                selector.MinimizeBox = false;

                Label lblMensaje = new Label
                {
                    Text = T("AgendaVariasOrdenes"),
                    Location = new Point(15, 15),
                    AutoSize = true
                };

                ComboBox cmbOrdenes = new ComboBox
                {
                    Location = new Point(15, 45),
                    Width = 250,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                foreach (int id in identificadores)
                {
                    cmbOrdenes.Items.Add(
                        string.Format(T("AgendaNumeroOrden"), id));
                }

                cmbOrdenes.SelectedIndex = 0;

                Button btnAceptar = new Button
                {
                    Text = T("AgendaConsultar"),
                    Location = new Point(105, 85),
                    DialogResult = DialogResult.OK
                };

                Button btnCancelar = new Button
                {
                    Text = T("AgendaCancelar"),
                    Location = new Point(190, 85),
                    DialogResult = DialogResult.Cancel
                };

                selector.Controls.Add(lblMensaje);
                selector.Controls.Add(cmbOrdenes);
                selector.Controls.Add(btnAceptar);
                selector.Controls.Add(btnCancelar);

                selector.AcceptButton = btnAceptar;
                selector.CancelButton = btnCancelar;

                if (selector.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                idOrden = identificadores[cmbOrdenes.SelectedIndex];
            }

            using FrmDetalleOrden formulario =
                new FrmDetalleOrden(_databaseConnection, idOrden);

            formulario.ShowDialog(this);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
