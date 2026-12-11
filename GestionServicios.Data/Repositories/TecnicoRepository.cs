using GestionServicios.Data.Connection;
using GestionServicios.Domain.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona las operaciones de acceso a datos de los técnicos.
    /// </summary>
    public class TecnicoRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Inicializa el repositorio de técnicos.
        /// </summary>
        /// <param name="databaseConnection">Conexión a la base de datos.</param>
        public TecnicoRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene todos los técnicos registrados.
        /// </summary>
        /// <returns>Lista de técnicos.</returns>
        public List<Tecnico> ObtenerTodos()
        {
            List<Tecnico> tecnicos = new List<Tecnico>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdTecnico, Nombre, Apellidos, Telefono,
                       Correo, Especialidad, FechaContratacion, Activo
                FROM Tecnicos
                ORDER BY IdTecnico DESC;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                tecnicos.Add(new Tecnico
                {
                    IdTecnico = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Apellidos = reader.GetString(2),
                    Telefono = reader.GetString(3),
                    Correo = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Especialidad = reader.GetString(5),
                    FechaContratacion = reader.GetDateTime(6),
                    Activo = reader.GetBoolean(7)
                });
            }

            return tecnicos;
        }

        /// <summary>
        /// Obtiene un técnico mediante su identificador.
        /// </summary>
        /// <param name="idTecnico">Identificador del técnico.</param>
        /// <returns>El técnico encontrado o null si no existe.</returns>
        public Tecnico? ObtenerPorId(int idTecnico)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdTecnico, Nombre, Apellidos, Telefono,
                       Correo, Especialidad, FechaContratacion, Activo
                FROM Tecnicos
                WHERE IdTecnico = @IdTecnico;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = idTecnico;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Tecnico
                {
                    IdTecnico = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Apellidos = reader.GetString(2),
                    Telefono = reader.GetString(3),
                    Correo = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Especialidad = reader.GetString(5),
                    FechaContratacion = reader.GetDateTime(6),
                    Activo = reader.GetBoolean(7)
                };
            }

            return null;
        }

        /// <summary>
        /// Registra un nuevo técnico y devuelve su identificador.
        /// </summary>
        /// <param name="tecnico">Datos del técnico que se registrará.</param>
        /// <returns>Identificador generado para el técnico.</returns>
        public int Agregar(Tecnico tecnico)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Tecnicos
                (Nombre, Apellidos, Telefono, Correo, Especialidad)
                OUTPUT INSERTED.IdTecnico
                VALUES
                (@Nombre, @Apellidos, @Telefono, @Correo, @Especialidad);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = tecnico.Nombre;
            command.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100).Value = tecnico.Apellidos;
            command.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20).Value = tecnico.Telefono;

            command.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value =
                (object?)tecnico.Correo ?? DBNull.Value;

            command.Parameters.Add("@Especialidad", SqlDbType.NVarChar, 100).Value =
                tecnico.Especialidad;

            return (int)command.ExecuteScalar()!;
        }

        /// <summary>
        /// Actualiza los datos de un técnico existente.
        /// </summary>
        /// <param name="tecnico">Datos actualizados del técnico.</param>
        /// <returns>True si se actualizó el registro.</returns>
        public bool Actualizar(Tecnico tecnico)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Tecnicos
                SET Nombre = @Nombre,
                    Apellidos = @Apellidos,
                    Telefono = @Telefono,
                    Correo = @Correo,
                    Especialidad = @Especialidad
                WHERE IdTecnico = @IdTecnico;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = tecnico.IdTecnico;
            command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = tecnico.Nombre;
            command.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100).Value = tecnico.Apellidos;
            command.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20).Value = tecnico.Telefono;

            command.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value =
                (object?)tecnico.Correo ?? DBNull.Value;

            command.Parameters.Add("@Especialidad", SqlDbType.NVarChar, 100).Value =
                tecnico.Especialidad;

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Desactiva un técnico sin eliminar su historial.
        /// </summary>
        /// <param name="idTecnico">Identificador del técnico.</param>
        /// <returns>True si se desactivó el registro.</returns>
        public bool Desactivar(int idTecnico)
        {
            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Tecnicos
                SET Activo = 0
                WHERE IdTecnico = @IdTecnico;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = idTecnico;

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Busca técnicos por nombre, apellidos, teléfono o especialidad.
        /// </summary>
        /// <param name="criterio">Texto que se utilizará para buscar.</param>
        /// <returns>Lista de técnicos que coinciden con el criterio.</returns>
        public List<Tecnico> Buscar(string criterio)
        {
            List<Tecnico> tecnicos = new List<Tecnico>();

            using SqlConnection connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"
                SELECT IdTecnico, Nombre, Apellidos, Telefono,
                       Correo, Especialidad, FechaContratacion, Activo
                FROM Tecnicos
                WHERE Nombre LIKE @Criterio
                   OR Apellidos LIKE @Criterio
                   OR Telefono LIKE @Criterio
                   OR Especialidad LIKE @Criterio
                ORDER BY IdTecnico DESC;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Criterio", SqlDbType.NVarChar, 120).Value =
                "%" + criterio.Trim() + "%";

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                tecnicos.Add(new Tecnico
                {
                    IdTecnico = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Apellidos = reader.GetString(2),
                    Telefono = reader.GetString(3),
                    Correo = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Especialidad = reader.GetString(5),
                    FechaContratacion = reader.GetDateTime(6),
                    Activo = reader.GetBoolean(7)
                });
            }

            return tecnicos;
        }
    }
}
