using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa a un técnico encargado de realizar los servicios y reparaciones.
    /// </summary>
    public class Tecnico
    {
        /// <summary>
        /// Identificador único del técnico.
        /// </summary>
        public int IdTecnico { get; set; }

        /// <summary>
        /// Nombre del técnico.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Apellidos del técnico.
        /// </summary>
        public string Apellidos { get; set; } = string.Empty;

        /// <summary>
        /// Número telefónico del técnico.
        /// </summary>
        public string Telefono { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico del técnico.
        /// </summary>
        public string? Correo { get; set; }

        /// <summary>
        /// Especialidad o área de conocimiento del técnico.
        /// </summary>
        public string Especialidad { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de contratación del técnico.
        /// </summary>
        public DateTime FechaContratacion { get; set; } = DateTime.Now;

        /// <summary>
        /// Indica si el técnico permanece activo.
        /// </summary>
        public bool Activo { get; set; } = true;
    }
}
