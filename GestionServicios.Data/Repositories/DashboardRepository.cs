using GestionServicios.Data.Connection;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona las consultas de información para el panel principal.
    /// </summary>
    public class DashboardRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Inicializa el repositorio del dashboard.
        /// </summary>
        /// <param name="databaseConnection">Conexión a SQL Server.</param>
        public DashboardRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene la cantidad de órdenes agrupadas por estado.
        /// </summary>
        /// <returns>Diccionario con el estado y su cantidad.</returns>
        public Dictionary<string, int> ObtenerConteoOrdenes()
        {
            Dictionary<string, int> cantidades =
                new Dictionary<string, int>();

            string query = @"
                SELECT Estado, COUNT(*) AS Cantidad
                FROM OrdenesServicio
                GROUP BY Estado;";

            using (SqlConnection connection =
                _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string estado = reader.GetString(0);
                        int cantidad = reader.GetInt32(1);

                        cantidades[estado] = cantidad;
                    }
                }
            }

            return cantidades;
        }

        /// <summary>
        /// Obtiene los ingresos de órdenes finalizadas durante el mes actual.
        /// </summary>
        /// <returns>Total de ingresos del mes.</returns>
        public decimal ObtenerIngresosMes()
        {
            string query = @"
                SELECT ISNULL(SUM(Total), 0)
                FROM OrdenesServicio
                WHERE Estado = 'Finalizada'
                  AND FechaHoraInicio >= @InicioMes
                  AND FechaHoraInicio < @InicioMesSiguiente;";

            DateTime inicioMes = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            using (SqlConnection connection =
                _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@InicioMes", SqlDbType.Date)
                        .Value = inicioMes;

                    command.Parameters.Add("@InicioMesSiguiente", SqlDbType.Date)
                        .Value = inicioMes.AddMonths(1);

                    return Convert.ToDecimal(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Obtiene los ingresos de órdenes finalizadas durante el día actual.
        /// </summary>
        /// <returns>Total de ingresos del día.</returns>
        public decimal ObtenerIngresosHoy()
        {
            string query = @"
                SELECT ISNULL(SUM(Total), 0)
                FROM OrdenesServicio
                WHERE Estado = 'Finalizada'
                  AND FechaHoraInicio >= @InicioDia
                  AND FechaHoraInicio < @InicioDiaSiguiente;";

            DateTime inicioDia = DateTime.Today;

            using (SqlConnection connection =
                _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@InicioDia", SqlDbType.Date)
                        .Value = inicioDia;

                    command.Parameters.Add("@InicioDiaSiguiente", SqlDbType.Date)
                        .Value = inicioDia.AddDays(1);

                    return Convert.ToDecimal(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Obtiene las próximas órdenes programadas que aún no han finalizado
        /// ni han sido canceladas.
        /// </summary>
        /// <returns>Tabla con las próximas órdenes.</returns>
        public DataTable ObtenerProximasOrdenes()
        {
            DataTable tabla = new DataTable();

            string query = @"
                SELECT TOP 10
                    o.IdOrdenServicio,
                    CONCAT(c.Nombre, ' ', c.Apellidos) AS Cliente,
                    CONCAT(e.Marca, ' ', e.Modelo) AS Equipo,
                    CONCAT(t.Nombre, ' ', t.Apellidos) AS Tecnico,
                    o.FechaHoraInicio,
                    o.Estado
                FROM OrdenesServicio o
                INNER JOIN Clientes c
                    ON o.IdCliente = c.IdCliente
                INNER JOIN Equipos e
                    ON o.IdEquipo = e.IdEquipo
                INNER JOIN Tecnicos t
                    ON o.IdTecnico = t.IdTecnico
                WHERE o.FechaHoraInicio >= @FechaActual
                  AND o.Estado IN ('Pendiente', 'EnProceso')
                ORDER BY o.FechaHoraInicio ASC;";

            using (SqlConnection connection =
                _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FechaActual", SqlDbType.DateTime2)
                        .Value = DateTime.Now;

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(tabla);
                    }
                }
            }

            return tabla;
        }
    }
}
