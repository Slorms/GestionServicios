using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa una refacción o insumo disponible para las reparaciones.
    /// </summary>
    public class Refaccion
    {
        /// <summary>
        /// Identificador único de la refacción.
        /// </summary>
        public int IdRefaccion { get; set; }

        /// <summary>
        /// Código único de identificación de la refacción.
        /// </summary>
        public string Codigo { get; set; } = string.Empty;

        /// <summary>
        /// Nombre de la refacción.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la refacción.
        /// </summary>
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Precio unitario de la refacción.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Cantidad disponible en inventario.
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// Indica si la refacción está disponible para su uso.
        /// </summary>
        public bool Activo { get; set; } = true;
    }
}