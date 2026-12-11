using GestionServicios.Data.Connection;
using GestionServicios.Domain.Entities;
using GestionServicios.Domain.Enums;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona los movimientos y las existencias del inventario.
    /// </summary>
    public class MovimientoInventarioRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Inicializa una nueva instancia del repositorio de movimientos.
        /// </summary>
        /// <param name="databaseConnection">Conexión a la base de datos.</param>
        public MovimientoInventarioRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene todos los movimientos registrados.
        /// </summary>
        /// <returns>Lista de movimientos de inventario.</returns>
        public List<MovimientoInventario> ObtenerTodos()
        {
            List<MovimientoInventario> movimientos = new List<MovimientoInventario>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdMovimiento, IdRefaccion, IdOrdenServicio,
                           TipoMovimiento, Cantidad, Motivo, FechaMovimiento
                    FROM MovimientosInventario
                    ORDER BY FechaMovimiento DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MovimientoInventario movimiento = new MovimientoInventario
                        {
                            IdMovimiento = reader.GetInt32(0),
                            IdRefaccion = reader.GetInt32(1),
                            IdOrdenServicio = reader.IsDBNull(2)
                                ? null
                                : reader.GetInt32(2),
                            TipoMovimiento = Enum.Parse<TipoMovimientoInventario>(reader.GetString(3)),
                            Cantidad = reader.GetInt32(4),
                            Motivo = reader.GetString(5),
                            FechaMovimiento = reader.GetDateTime(6)
                        };

                        movimientos.Add(movimiento);
                    }
                }
            }

            return movimientos;
        }

        /// <summary>
        /// Obtiene un movimiento mediante su identificador.
        /// </summary>
        /// <param name="id">Identificador del movimiento.</param>
        /// <returns>Movimiento encontrado o null si no existe.</returns>
        public MovimientoInventario? ObtenerPorId(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdMovimiento, IdRefaccion, IdOrdenServicio,
                           TipoMovimiento, Cantidad, Motivo, FechaMovimiento
                    FROM MovimientosInventario
                    WHERE IdMovimiento = @IdMovimiento;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdMovimiento", SqlDbType.Int).Value = id;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MovimientoInventario
                            {
                                IdMovimiento = reader.GetInt32(0),
                                IdRefaccion = reader.GetInt32(1),
                                IdOrdenServicio = reader.IsDBNull(2)
                                    ? null
                                    : reader.GetInt32(2),
                                TipoMovimiento = Enum.Parse<TipoMovimientoInventario>(reader.GetString(3)),
                                Cantidad = reader.GetInt32(4),
                                Motivo = reader.GetString(5),
                                FechaMovimiento = reader.GetDateTime(6)
                            };
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Registra un movimiento y actualiza las existencias de la refacción
        /// dentro de una misma transacción.
        /// </summary>
        /// <param name="movimiento">Datos del movimiento que se registrará.</param>
        public void RegistrarMovimiento(MovimientoInventario movimiento)
        {
            if (movimiento.Cantidad <= 0)
            {
                throw new ArgumentException(
                    "La cantidad debe ser mayor que cero.");
            }

            if (string.IsNullOrWhiteSpace(movimiento.Motivo))
            {
                throw new ArgumentException(
                    "El motivo del movimiento es obligatorio.");
            }

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int stockActual;

                        string consultaStock = @"
                            SELECT Stock
                            FROM Refacciones WITH (UPDLOCK, HOLDLOCK)
                            WHERE IdRefaccion = @IdRefaccion
                              AND Activo = 1;";

                        using (SqlCommand command = new SqlCommand(
                            consultaStock, connection, transaction))
                        {
                            command.Parameters.Add("@IdRefaccion", SqlDbType.Int)
                                .Value = movimiento.IdRefaccion;

                            object? resultado = command.ExecuteScalar();

                            if (resultado == null || resultado == DBNull.Value)
                            {
                                throw new InvalidOperationException(
                                    "La refacción no existe o está desactivada.");
                            }

                            stockActual = Convert.ToInt32(resultado);
                        }

                        int nuevoStock;

                        switch (movimiento.TipoMovimiento)
                        {
                            case TipoMovimientoInventario.Entrada:
                                nuevoStock = stockActual + movimiento.Cantidad;
                                break;

                            case TipoMovimientoInventario.Salida:
                                nuevoStock = stockActual - movimiento.Cantidad;

                                if (nuevoStock < 0)
                                {
                                    throw new InvalidOperationException(
                                        "No hay existencias suficientes para realizar la salida.");
                                }

                                break;

                            case TipoMovimientoInventario.Ajuste:
                                nuevoStock = movimiento.Cantidad;
                                break;

                            default:
                                throw new ArgumentException(
                                    "El tipo de movimiento no es válido.");
                        }

                        string actualizarStock = @"
                            UPDATE Refacciones
                            SET Stock = @Stock
                            WHERE IdRefaccion = @IdRefaccion;";

                        using (SqlCommand command = new SqlCommand(
                            actualizarStock, connection, transaction))
                        {
                            command.Parameters.Add("@Stock", SqlDbType.Int)
                                .Value = nuevoStock;

                            command.Parameters.Add("@IdRefaccion", SqlDbType.Int)
                                .Value = movimiento.IdRefaccion;

                            command.ExecuteNonQuery();
                        }

                        string insertarMovimiento = @"
                            INSERT INTO MovimientosInventario
                            (IdRefaccion, IdOrdenServicio, TipoMovimiento,
                             Cantidad, Motivo, FechaMovimiento)
                            VALUES
                            (@IdRefaccion, @IdOrdenServicio, @TipoMovimiento,
                             @Cantidad, @Motivo, @FechaMovimiento);";

                        using (SqlCommand command = new SqlCommand(
                            insertarMovimiento, connection, transaction))
                        {
                            command.Parameters.Add("@IdRefaccion", SqlDbType.Int)
                                .Value = movimiento.IdRefaccion;

                            command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                                .Value = movimiento.IdOrdenServicio.HasValue
                                    ? movimiento.IdOrdenServicio.Value
                                    : DBNull.Value;

                            command.Parameters.Add("@TipoMovimiento", SqlDbType.NVarChar, 20)
                                .Value = movimiento.TipoMovimiento.ToString();

                            command.Parameters.Add("@Cantidad", SqlDbType.Int)
                                .Value = movimiento.Cantidad;

                            command.Parameters.Add("@Motivo", SqlDbType.NVarChar, 250)
                                .Value = movimiento.Motivo.Trim();

                            command.Parameters.Add("@FechaMovimiento", SqlDbType.DateTime)
                                .Value = movimiento.FechaMovimiento == default
                                    ? DateTime.Now
                                    : movimiento.FechaMovimiento;

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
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
