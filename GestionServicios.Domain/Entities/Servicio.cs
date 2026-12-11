using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa un servicio ofrecido por el centro de servicio técnico.
    /// </summary>
    public class Servicio
    {
        /// <summary>
        /// Identificador único del servicio.
        /// </summary>
        public int IdServicio { get; set; }

        /// <summary>
        /// Nombre del servicio.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Descripción del servicio.
        /// </summary>
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Precio base del servicio antes de impuestos.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Tiempo estimado para realizar el servicio en minutos.
        /// </summary>
        public int DuracionMinutos { get; set; }

        /// <summary>
        /// Indica si el servicio está disponible.
        /// </summary>
        public bool Activo { get; set; } = true;
    }
}