using GestionServicios.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa una orden de servicio solicitada por un cliente.
    /// </summary>
    public class OrdenServicio
    {
        /// <summary>
        /// Identificador único de la orden.
        /// </summary>
        public int IdOrdenServicio { get; set; }

        /// <summary>
        /// Identificador del cliente que solicita el servicio.
        /// </summary>
        public int IdCliente { get; set; }

        /// <summary>
        /// Identificador del equipo que requiere atención.
        /// </summary>
        public int IdEquipo { get; set; }

        /// <summary>
        /// Identificador del técnico asignado.
        /// </summary>
        public int IdTecnico { get; set; }

        /// <summary>
        /// Fecha y hora programada para iniciar el servicio.
        /// </summary>
        public DateTime FechaHoraInicio { get; set; }

        /// <summary>
        /// Fecha y hora estimada de finalización.
        /// </summary>
        public DateTime FechaHoraFin { get; set; }

        /// <summary>
        /// Diagnóstico del problema presentado por el equipo.
        /// </summary>
        public string Diagnostico { get; set; } = string.Empty;

        /// <summary>
        /// Descripción del trabajo realizado.
        /// </summary>
        public string? DescripcionTrabajo { get; set; }

        /// <summary>
        /// Estado actual de la orden.
        /// </summary>
        public EstadoOrdenServicio Estado { get; set; } =
            EstadoOrdenServicio.Pendiente;

        /// <summary>
        /// Subtotal de los servicios y refacciones.
        /// </summary>
        public decimal Subtotal { get; set; }

        /// <summary>
        /// Importe correspondiente a los impuestos.
        /// </summary>
        public decimal Impuesto { get; set; }

        /// <summary>
        /// Importe total de la orden.
        /// </summary>
        public decimal Total { get; set; }

        /// <summary>
        /// Fecha de creación de la orden.
        /// </summary>
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}