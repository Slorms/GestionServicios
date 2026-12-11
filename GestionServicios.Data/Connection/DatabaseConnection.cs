using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionServicios.Data.Connection
{
    /// <summary>
    /// Proporciona conexiones a la base de datos del sistema.
    /// </summary>
    public class DatabaseConnection
    {
        private readonly string _connectionString;

        /// <summary>
        /// Inicializa la conexión con la cadena recibida.
        /// </summary>
        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Crea y devuelve una conexión a SQL Server.
        /// </summary>
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}