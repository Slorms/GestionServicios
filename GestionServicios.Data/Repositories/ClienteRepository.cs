using GestionServicios.Data.Connection;
using GestionServicios.Domain.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona las operaciones de acceso a datos de los clientes.
    /// </summary>
    public class ClienteRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public ClienteRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene todos los clientes registrados.
        /// </summary>
        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> clientes = new List<Cliente>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdCliente, Nombre, Apellidos, Telefono,
                       Correo, Direccion, FechaRegistro, Activo
                FROM Clientes
                ORDER BY IdCliente DESC;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                clientes.Add(new Cliente
                {
                    IdCliente = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Apellidos = reader.GetString(2),
                    Telefono = reader.GetString(3),
                    Correo = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Direccion = reader.IsDBNull(5) ? null : reader.GetString(5),
                    FechaRegistro = reader.GetDateTime(6),
                    Activo = reader.GetBoolean(7)
                });
            }

            return clientes;
        }


        /// <summary>
        /// Busca clientes por nombre, apellidos o teléfono.
        /// </summary>
        public List<Cliente> Buscar(string criterio)
        {
            List<Cliente> clientes = new List<Cliente>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdCliente, Nombre, Apellidos, Telefono,
                       Correo, Direccion, FechaRegistro, Activo
                FROM Clientes
                WHERE Nombre LIKE @Criterio
                   OR Apellidos LIKE @Criterio
                   OR Telefono LIKE @Criterio
                ORDER BY IdCliente DESC;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Criterio", SqlDbType.NVarChar, 120).Value =
                "%" + criterio.Trim() + "%";

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                clientes.Add(new Cliente
                {
                    IdCliente = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Apellidos = reader.GetString(2),
                    Telefono = reader.GetString(3),
                    Correo = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Direccion = reader.IsDBNull(5) ? null : reader.GetString(5),
                    FechaRegistro = reader.GetDateTime(6),
                    Activo = reader.GetBoolean(7)
                });
            }

            return clientes;
        }

        /// <summary>
        /// Busca un cliente mediante su identificador.
        /// </summary>
        public Cliente? ObtenerPorId(int idCliente)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdCliente, Nombre, Apellidos, Telefono,
                       Correo, Direccion, FechaRegistro, Activo
                FROM Clientes
                WHERE IdCliente = @IdCliente;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new Cliente
            {
                IdCliente = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Apellidos = reader.GetString(2),
                Telefono = reader.GetString(3),
                Correo = reader.IsDBNull(4) ? null : reader.GetString(4),
                Direccion = reader.IsDBNull(5) ? null : reader.GetString(5),
                FechaRegistro = reader.GetDateTime(6),
                Activo = reader.GetBoolean(7)
            };
        }

        /// <summary>
        /// Registra un nuevo cliente y devuelve su identificador.
        /// </summary>
        public int Agregar(Cliente cliente)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Clientes
                (Nombre, Apellidos, Telefono, Correo, Direccion)
                OUTPUT INSERTED.IdCliente
                VALUES
                (@Nombre, @Apellidos, @Telefono, @Correo, @Direccion);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = cliente.Nombre;
            command.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 120).Value = cliente.Apellidos;
            command.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20).Value = cliente.Telefono;
            command.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value =
                (object?)cliente.Correo ?? DBNull.Value;
            command.Parameters.Add("@Direccion", SqlDbType.NVarChar, 250).Value =
                (object?)cliente.Direccion ?? DBNull.Value;

            return (int)command.ExecuteScalar()!;
        }

        /// <summary>
        /// Actualiza los datos de un cliente existente.
        /// </summary>
        public bool Actualizar(Cliente cliente)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Clientes
                SET Nombre = @Nombre,
                    Apellidos = @Apellidos,
                    Telefono = @Telefono,
                    Correo = @Correo,
                    Direccion = @Direccion
                WHERE IdCliente = @IdCliente;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = cliente.IdCliente;
            command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = cliente.Nombre;
            command.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 120).Value = cliente.Apellidos;
            command.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20).Value = cliente.Telefono;
            command.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value =
                (object?)cliente.Correo ?? DBNull.Value;
            command.Parameters.Add("@Direccion", SqlDbType.NVarChar, 250).Value =
                (object?)cliente.Direccion ?? DBNull.Value;

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Desactiva un cliente sin eliminar su historial.
        /// </summary>
        public bool Desactivar(int idCliente)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Clientes
                SET Activo = 0
                WHERE IdCliente = @IdCliente;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;

            return command.ExecuteNonQuery() > 0;
        }
    }
}