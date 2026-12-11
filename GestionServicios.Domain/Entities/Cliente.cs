using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Entities
{
    /// <summary>
    /// Representa a un cliente registrado en el centro de servicio técnico.
    /// </summary>
    public class Cliente
    {
        /// <summary>
        /// Identificador único del cliente.
        /// </summary>
        public int IdCliente { get; set; }

        /// <summary>
        /// Nombre del cliente.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Apellidos del cliente.
        /// </summary>
        public string Apellidos { get; set; } = string.Empty;

        /// <summary>
        /// Número telefónico de contacto.
        /// </summary>
        public string Telefono { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico del cliente.
        /// </summary>
        public string? Correo { get; set; }

        /// <summary>
        /// Dirección del cliente.
        /// </summary>
        public string? Direccion { get; set; }

        /// <summary>
        /// Fecha en que se registró el cliente.
        /// </summary>
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        /// <summary>
        /// Indica si el cliente permanece activo.
        /// </summary>
        public bool Activo { get; set; } = true;
    }
}