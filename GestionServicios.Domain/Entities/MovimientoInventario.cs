using GestionServicios.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa un movimiento de entrada o salida de inventario.
    /// </summary>
    public class MovimientoInventario
    {
        /// <summary>
        /// Identificador único del movimiento.
        /// </summary>
        public int IdMovimiento { get; set; }

        /// <summary>
        /// Identificador de la refacción involucrada.
        /// </summary>
        public int IdRefaccion { get; set; }

        /// <summary>
        /// Identificador de la orden relacionada, si existe.
        /// </summary>
        public int? IdOrdenServicio { get; set; }

        /// <summary>
        /// Tipo de movimiento realizado.
        /// </summary>
        public TipoMovimientoInventario TipoMovimiento { get; set; }

        /// <summary>
        /// Cantidad de unidades involucradas.
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// Motivo o descripción del movimiento.
        /// </summary>
        public string Motivo { get; set; } = string.Empty;

        /// <summary>
        /// Fecha y hora en que se realizó el movimiento.
        /// </summary>
        public DateTime FechaMovimiento { get; set; } = DateTime.Now;
    }
}