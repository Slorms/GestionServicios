using GestionServicios.Data.Connection;
using GestionServicios.Domain.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona las operaciones de acceso a datos de los servicios.
    /// </summary>
    public class ServicioRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Inicializa el repositorio de servicios.
        /// </summary>
        public ServicioRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene todos los servicios registrados.
        /// </summary>
        /// <returns>Lista de servicios.</returns>
        public List<Servicio> ObtenerTodos()
        {
            List<Servicio> servicios = new List<Servicio>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdServicio, Nombre, Descripcion,
                       Precio, DuracionMinutos, Activo
                FROM Servicios
                ORDER BY IdServicio DESC;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                servicios.Add(new Servicio
                {
                    IdServicio = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Precio = reader.GetDecimal(3),
                    DuracionMinutos = reader.GetInt32(4),
                    Activo = reader.GetBoolean(5)
                });
            }

            return servicios;
        }

        /// <summary>
        /// Obtiene un servicio mediante su identificador.
        /// </summary>
        public Servicio? ObtenerPorId(int idServicio)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdServicio, Nombre, Descripcion,
                       Precio, DuracionMinutos, Activo
                FROM Servicios
                WHERE IdServicio = @IdServicio;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdServicio", SqlDbType.Int).Value = idServicio;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Servicio
                {
                    IdServicio = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Precio = reader.GetDecimal(3),
                    DuracionMinutos = reader.GetInt32(4),
                    Activo = reader.GetBoolean(5)
                };
            }

            return null;
        }

        /// <summary>
        /// Registra un nuevo servicio y devuelve su identificador.
        /// </summary>
        public int Agregar(Servicio servicio)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Servicios
                (Nombre, Descripcion, Precio, DuracionMinutos)
                OUTPUT INSERTED.IdServicio
                VALUES
                (@Nombre, @Descripcion, @Precio, @DuracionMinutos);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                servicio.Nombre;

            command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                (object?)servicio.Descripcion ?? DBNull.Value;

            command.Parameters.Add("@Precio", SqlDbType.Decimal).Value =
                servicio.Precio;

            command.Parameters.Add("@DuracionMinutos", SqlDbType.Int).Value =
                servicio.DuracionMinutos;

            return (int)command.ExecuteScalar()!;
        }

        /// <summary>
        /// Actualiza los datos de un servicio existente.
        /// </summary>
        public bool Actualizar(Servicio servicio)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Servicios
                SET Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    Precio = @Precio,
                    DuracionMinutos = @DuracionMinutos
                WHERE IdServicio = @IdServicio;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdServicio", SqlDbType.Int).Value =
                servicio.IdServicio;

            command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                servicio.Nombre;

            command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                (object?)servicio.Descripcion ?? DBNull.Value;

            command.Parameters.Add("@Precio", SqlDbType.Decimal).Value =
                servicio.Precio;

            command.Parameters.Add("@DuracionMinutos", SqlDbType.Int).Value =
                servicio.DuracionMinutos;

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Desactiva un servicio sin eliminar su registro.
        /// </summary>
        public bool Desactivar(int idServicio)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Servicios
                SET Activo = 0
                WHERE IdServicio = @IdServicio;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdServicio", SqlDbType.Int).Value = idServicio;

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Busca servicios por nombre o descripción.
        /// </summary>
        public List<Servicio> Buscar(string criterio)
        {
            List<Servicio> servicios = new List<Servicio>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdServicio, Nombre, Descripcion,
                       Precio, DuracionMinutos, Activo
                FROM Servicios
                WHERE Nombre LIKE @Criterio
                   OR Descripcion LIKE @Criterio
                ORDER BY IdServicio DESC;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Criterio", SqlDbType.NVarChar, 120).Value =
                "%" + criterio.Trim() + "%";

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                servicios.Add(new Servicio
                {
                    IdServicio = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Precio = reader.GetDecimal(3),
                    DuracionMinutos = reader.GetInt32(4),
                    Activo = reader.GetBoolean(5)
                });
            }

            return servicios;
        }
    }
}
