using GestionServicios.Data.Connection;
using GestionServicios.Domain.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona las operaciones de acceso a datos de las refacciones.
    /// </summary>
    public class RefaccionRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Inicializa una nueva instancia del repositorio de refacciones.
        /// </summary>
        public RefaccionRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene todas las refacciones registradas en la base de datos.
        /// </summary>
        /// <returns>Lista de refacciones.</returns>
        public List<Refaccion> ObtenerTodos()
        {
            List<Refaccion> refacciones = new List<Refaccion>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdRefaccion, Codigo, Nombre, Descripcion,
                           Precio, Stock, Activo
                    FROM Refacciones
                    ORDER BY IdRefaccion DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Refaccion refaccion = new Refaccion
                        {
                            IdRefaccion = reader.GetInt32(0),
                            Codigo = reader.GetString(1),
                            Nombre = reader.GetString(2),
                            Descripcion = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            Precio = reader.GetDecimal(4),
                            Stock = reader.GetInt32(5),
                            Activo = reader.GetBoolean(6)
                        };

                        refacciones.Add(refaccion);
                    }
                }
            }

            return refacciones;
        }

        /// <summary>
        /// Obtiene una refacción mediante su identificador.
        /// </summary>
        /// <returns>La refacción encontrada o null si no existe.</returns>
        public Refaccion? ObtenerPorId(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdRefaccion, Codigo, Nombre, Descripcion,
                           Precio, Stock, Activo
                    FROM Refacciones
                    WHERE IdRefaccion = @IdRefaccion;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdRefaccion", SqlDbType.Int).Value = id;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Refaccion
                            {
                                IdRefaccion = reader.GetInt32(0),
                                Codigo = reader.GetString(1),
                                Nombre = reader.GetString(2),
                                Descripcion = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                Precio = reader.GetDecimal(4),
                                Stock = reader.GetInt32(5),
                                Activo = reader.GetBoolean(6)
                            };
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Registra una nueva refacción en la base de datos.
        /// </summary>
        public void Agregar(Refaccion refaccion)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Refacciones
                    (Codigo, Nombre, Descripcion, Precio, Stock, Activo)
                    VALUES
                    (@Codigo, @Nombre, @Descripcion, @Precio, @Stock, @Activo);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Codigo", SqlDbType.NVarChar, 50).Value = refaccion.Codigo;
                    command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = refaccion.Nombre;
                    command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                        string.IsNullOrWhiteSpace(refaccion.Descripcion)
                        ? DBNull.Value
                        : refaccion.Descripcion;

                    command.Parameters.Add("@Precio", SqlDbType.Decimal).Value = refaccion.Precio;
                    command.Parameters.Add("@Stock", SqlDbType.Int).Value = refaccion.Stock;
                    command.Parameters.Add("@Activo", SqlDbType.Bit).Value = refaccion.Activo;

                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Actualiza los datos de una refacción existente.
        /// </summary>
        public void Actualizar(Refaccion refaccion)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Refacciones
                    SET Codigo = @Codigo,
                        Nombre = @Nombre,
                        Descripcion = @Descripcion,
                        Precio = @Precio,
                        Stock = @Stock,
                        Activo = @Activo
                    WHERE IdRefaccion = @IdRefaccion;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdRefaccion", SqlDbType.Int).Value = refaccion.IdRefaccion;
                    command.Parameters.Add("@Codigo", SqlDbType.NVarChar, 50).Value = refaccion.Codigo;
                    command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = refaccion.Nombre;
                    command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                        string.IsNullOrWhiteSpace(refaccion.Descripcion)
                        ? DBNull.Value
                        : refaccion.Descripcion;

                    command.Parameters.Add("@Precio", SqlDbType.Decimal).Value = refaccion.Precio;
                    command.Parameters.Add("@Stock", SqlDbType.Int).Value = refaccion.Stock;
                    command.Parameters.Add("@Activo", SqlDbType.Bit).Value = refaccion.Activo;

                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Desactiva una refacción sin eliminar su registro.
        /// </summary>
        public void Desactivar(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Refacciones
                    SET Activo = 0
                    WHERE IdRefaccion = @IdRefaccion;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdRefaccion", SqlDbType.Int).Value = id;
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Busca refacciones por código, nombre o descripción.
        /// </summary>
        /// <returns>Lista de refacciones que coinciden con el criterio de búsqueda.</returns>
        public List<Refaccion> Buscar(string texto)
        {
            List<Refaccion> refacciones = new List<Refaccion>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdRefaccion, Codigo, Nombre, Descripcion,
                           Precio, Stock, Activo
                    FROM Refacciones
                    WHERE Codigo LIKE @Texto
                       OR Nombre LIKE @Texto
                       OR Descripcion LIKE @Texto
                    ORDER BY IdRefaccion DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Texto", SqlDbType.NVarChar, 250).Value = "%" + texto + "%";

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Refaccion refaccion = new Refaccion
                            {
                                IdRefaccion = reader.GetInt32(0),
                                Codigo = reader.GetString(1),
                                Nombre = reader.GetString(2),
                                Descripcion = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                Precio = reader.GetDecimal(4),
                                Stock = reader.GetInt32(5),
                                Activo = reader.GetBoolean(6)
                            };

                            refacciones.Add(refaccion);
                        }
                    }
                }
            }

            return refacciones;
        }

        public (int Insertadas, int Actualizadas) SincronizarImportacion(
            List<Refaccion> refacciones)
        {
            int insertadas = 0;
            int actualizadas = 0;

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Obtener los códigos existentes en memoria.
                        Dictionary<string, int> existentes =
                            new(StringComparer.OrdinalIgnoreCase);

                        string consulta = @"
                    SELECT IdRefaccion, Codigo
                    FROM Refacciones WITH (UPDLOCK, HOLDLOCK);";

                        using (SqlCommand command = new SqlCommand(
                            consulta, connection, transaction))
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                existentes[reader.GetString(1)] =
                                    reader.GetInt32(0);
                            }
                        }

                        foreach (Refaccion refaccion in refacciones)
                        {
                            if (existentes.TryGetValue(
                                refaccion.Codigo, out int idExistente))
                            {
                                // Si existe, actualizar únicamente el precio.
                                string actualizar = @"
                            UPDATE Refacciones
                            SET Precio = @Precio
                            WHERE IdRefaccion = @IdRefaccion;";

                                using SqlCommand command = new SqlCommand(
                                    actualizar, connection, transaction);

                                SqlParameter precio = command.Parameters.Add(
                                    "@Precio", SqlDbType.Decimal);

                                precio.Precision = 12;
                                precio.Scale = 2;
                                precio.Value = refaccion.Precio;

                                command.Parameters.Add(
                                    "@IdRefaccion", SqlDbType.Int).Value =
                                    idExistente;

                                command.ExecuteNonQuery();
                                actualizadas++;
                            }
                            else
                            {
                                // Si no existe, insertar una refacción nueva.
                                string insertar = @"
                            INSERT INTO Refacciones
                            (Codigo, Nombre, Descripcion, Precio, Stock, Activo)
                            VALUES
                            (@Codigo, @Nombre, @Descripcion,
                             @Precio, @Stock, @Activo);";

                                using SqlCommand command = new SqlCommand(
                                    insertar, connection, transaction);

                                command.Parameters.Add(
                                    "@Codigo", SqlDbType.NVarChar, 50).Value =
                                    refaccion.Codigo;

                                command.Parameters.Add(
                                    "@Nombre", SqlDbType.NVarChar, 100).Value =
                                    refaccion.Nombre;

                                command.Parameters.Add(
                                    "@Descripcion", SqlDbType.NVarChar, 250).Value =
                                    string.IsNullOrWhiteSpace(refaccion.Descripcion)
                                        ? DBNull.Value
                                        : refaccion.Descripcion;

                                SqlParameter precio = command.Parameters.Add(
                                    "@Precio", SqlDbType.Decimal);

                                precio.Precision = 12;
                                precio.Scale = 2;
                                precio.Value = refaccion.Precio;

                                command.Parameters.Add(
                                    "@Stock", SqlDbType.Int).Value =
                                    refaccion.Stock;

                                command.Parameters.Add(
                                    "@Activo", SqlDbType.Bit).Value =
                                    refaccion.Activo;

                                command.ExecuteNonQuery();
                                insertadas++;

                                existentes.Add(refaccion.Codigo, 0);
                            }
                        }

                        transaction.Commit();

                        return (insertadas, actualizadas);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


    }
}
