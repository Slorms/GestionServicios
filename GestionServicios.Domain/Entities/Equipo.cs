using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa un equipo de cómputo registrado en el sistema.
    /// </summary>
    public class Equipo
    {
        /// <summary>
        /// Identificador único del equipo.
        /// </summary>
        public int IdEquipo { get; set; }

        /// <summary>
        /// Identificador del cliente propietario del equipo.
        /// </summary>
        public int IdCliente { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del cliente propietario del equipo.
        /// </summary>
        public string? NombreCliente { get; set; }

        /// <summary>
        /// Tipo de equipo (Laptop, PC de escritorio, Impresora).
        /// </summary>
        public string TipoEquipo { get; set; } = string.Empty;

        /// <summary>
        /// Marca del equipo.
        /// </summary>
        public string Marca { get; set; } = string.Empty;

        /// <summary>
        /// Modelo del equipo.
        /// </summary>
        public string Modelo { get; set; } = string.Empty;

        /// <summary>
        /// Número de serie del equipo.
        /// </summary>
        public string? NumeroSerie { get; set; }

        /// <summary>
        /// Descripción o características adicionales.
        /// </summary>
        public string? Descripcion { get; set; }

        /// <summary>
        /// Fecha de registro del equipo.
        /// </summary>
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        /// <summary>
        /// Indica si el equipo permanece activo.
        /// </summary>
        public bool Activo { get; set; } = true;
    }
}