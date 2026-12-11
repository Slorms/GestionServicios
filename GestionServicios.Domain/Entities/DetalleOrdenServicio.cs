using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa un servicio o refacción incluido en una orden.
    /// </summary>
    public class DetalleOrdenServicio
    {
        /// <summary>
        /// Identificador único del detalle.
        /// </summary>
        public int IdDetalle { get; set; }

        /// <summary>
        /// Identificador de la orden de servicio.
        /// </summary>
        public int IdOrdenServicio { get; set; }

        /// <summary>
        /// Identificador del servicio asociado, si corresponde.
        /// </summary>
        public int? IdServicio { get; set; }

        /// <summary>
        /// Identificador de la refacción asociada, si corresponde.
        /// </summary>
        public int? IdRefaccion { get; set; }

        /// <summary>
        /// Descripción del concepto agregado a la orden.
        /// </summary>
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Cantidad de servicios o refacciones utilizados.
        /// </summary>
        public int Cantidad { get; set; } = 1;

        /// <summary>
        /// Precio unitario del concepto.
        /// </summary>
        public decimal PrecioUnitario { get; set; }

        /// <summary>
        /// Importe total del detalle.
        /// </summary>
        public decimal Subtotal { get; set; }
    }
}