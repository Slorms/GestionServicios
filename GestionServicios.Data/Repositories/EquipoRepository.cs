using GestionServicios.Data.Connection;
using GestionServicios.Domain.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona las operaciones de acceso a datos de los equipos.
    /// </summary>
    public class EquipoRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public EquipoRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene todos los equipos registrados junto con el nombre de su cliente.
        /// </summary>
        /// <returns>Lista de equipos con información de sus propietarios.</returns>
        public List<Equipo> ObtenerTodos()
        {
            List<Equipo> equipos = new List<Equipo>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT E.IdEquipo, E.IdCliente, C.Nombre AS NombreCliente,
                       E.TipoEquipo, E.Marca, E.Modelo, E.NumeroSerie,
                       E.Descripcion, E.FechaRegistro, E.Activo
                FROM Equipos E
                INNER JOIN Clientes C ON E.IdCliente = C.IdCliente
                ORDER BY E.IdEquipo DESC;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                equipos.Add(new Equipo
                {
                    IdEquipo = reader.GetInt32(0),
                    IdCliente = reader.GetInt32(1),
                    NombreCliente = reader.GetString(2),
                    TipoEquipo = reader.GetString(3),
                    Marca = reader.GetString(4),
                    Modelo = reader.GetString(5),
                    NumeroSerie = reader.IsDBNull(6) ? null : reader.GetString(6),
                    Descripcion = reader.IsDBNull(7) ? null : reader.GetString(7),
                    FechaRegistro = reader.GetDateTime(8),
                    Activo = reader.GetBoolean(9)
                });
            }

            return equipos;
        }

        /// <summary>
        /// Registra un nuevo equipo y devuelve su identificador.
        /// </summary>
        public int Agregar(Equipo equipo)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Equipos
                (IdCliente, TipoEquipo, Marca, Modelo, NumeroSerie, Descripcion)
                OUTPUT INSERTED.IdEquipo
                VALUES
                (@IdCliente, @TipoEquipo, @Marca, @Modelo, @NumeroSerie, @Descripcion);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = equipo.IdCliente;
            command.Parameters.Add("@TipoEquipo", SqlDbType.NVarChar, 50).Value = equipo.TipoEquipo;
            command.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = equipo.Marca;
            command.Parameters.Add("@Modelo", SqlDbType.NVarChar, 80).Value = equipo.Modelo;

            command.Parameters.Add("@NumeroSerie", SqlDbType.NVarChar, 80).Value =
                (object?)equipo.NumeroSerie ?? DBNull.Value;

            command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                (object?)equipo.Descripcion ?? DBNull.Value;

            return (int)command.ExecuteScalar()!;
        }

        /// <summary>
        /// Actualiza los datos de un equipo existente.
        /// </summary>
        public bool Actualizar(Equipo equipo)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Equipos
                SET IdCliente = @IdCliente,
                    TipoEquipo = @TipoEquipo,
                    Marca = @Marca,
                    Modelo = @Modelo,
                    NumeroSerie = @NumeroSerie,
                    Descripcion = @Descripcion
                WHERE IdEquipo = @IdEquipo;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = equipo.IdEquipo;
            command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = equipo.IdCliente;
            command.Parameters.Add("@TipoEquipo", SqlDbType.NVarChar, 50).Value = equipo.TipoEquipo;
            command.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = equipo.Marca;
            command.Parameters.Add("@Modelo", SqlDbType.NVarChar, 80).Value = equipo.Modelo;

            command.Parameters.Add("@NumeroSerie", SqlDbType.NVarChar, 80).Value =
                (object?)equipo.NumeroSerie ?? DBNull.Value;

            command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                (object?)equipo.Descripcion ?? DBNull.Value;

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Desactiva un equipo sin eliminar su historial.
        /// </summary>
        public bool Desactivar(int idEquipo)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Equipos
                SET Activo = 0
                WHERE IdEquipo = @IdEquipo;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = idEquipo;

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Busca equipos por tipo, marca, modelo o número de serie.
        /// </summary>
        public List<Equipo> Buscar(string criterio)
        {
            List<Equipo> equipos = new List<Equipo>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdEquipo, IdCliente, TipoEquipo, Marca,
                       Modelo, NumeroSerie, Descripcion,
                       FechaRegistro, Activo
                FROM Equipos
                WHERE TipoEquipo LIKE @Criterio
                   OR Marca LIKE @Criterio
                   OR Modelo LIKE @Criterio
                   OR NumeroSerie LIKE @Criterio
                ORDER BY IdEquipo DESC;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Criterio", SqlDbType.NVarChar, 120).Value =
                "%" + criterio.Trim() + "%";

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                equipos.Add(new Equipo
                {
                    IdEquipo = reader.GetInt32(0),
                    IdCliente = reader.GetInt32(1),
                    TipoEquipo = reader.GetString(2),
                    Marca = reader.GetString(3),
                    Modelo = reader.GetString(4),
                    NumeroSerie = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Descripcion = reader.IsDBNull(6) ? null : reader.GetString(6),
                    FechaRegistro = reader.GetDateTime(7),
                    Activo = reader.GetBoolean(8)
                });
            }

            return equipos;
        }

    }
}