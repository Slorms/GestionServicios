using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Domain.Enums
{
    /// <summary>
    /// Define los posibles estados de una orden de servicio.
    /// </summary>
    public enum EstadoOrdenServicio
    {
        Pendiente,
        EnProceso,
        Finalizada,
        Cancelada
    }
}