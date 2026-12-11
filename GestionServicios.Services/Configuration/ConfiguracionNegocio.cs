using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Services.Configuration
{
    /// <summary>
    /// Representa los parámetros operativos del negocio.
    /// </summary>
    public class ConfiguracionNegocio
    {
        /// <summary>
        /// Obtiene o establece el nombre comercial del negocio.
        /// </summary>
        public string NombreComercial { get; set; } =
            "Centro de Servicio Técnico";

        /// <summary>
        /// Obtiene o establece la tasa de impuesto aplicable.
        /// </summary>
        public decimal TasaImpuesto { get; set; } = 0.16m;

        /// <summary>
        /// Obtiene o establece la hora de apertura.
        /// </summary>
        public string HoraApertura { get; set; } = "08:00";

        /// <summary>
        /// Obtiene o establece la hora de cierre.
        /// </summary>
        public string HoraCierre { get; set; } = "18:00";

        /// <summary>
        /// Obtiene o establece el código de moneda.
        /// </summary>
        public string Moneda { get; set; } = "MXN";

        /// <summary>
        /// Obtiene o establece el idioma predeterminado.
        /// </summary>
        public string IdiomaPredeterminado { get; set; } = "es";
    }
}