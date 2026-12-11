using GestionServicios.Data.Connection;
using GestionServicios.Domain.Entities;
using GestionServicios.Domain.Enums;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Gestiona el acceso a datos de las órdenes de servicio y sus detalles.
    /// </summary>
    public class OrdenServicioRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Inicializa el repositorio de órdenes de servicio.
        /// </summary>
        /// <param name="databaseConnection">Conexión a SQL Server.</param>
        public OrdenServicioRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Obtiene todas las órdenes registradas.
        /// </summary>
        /// <returns>Lista de órdenes de servicio.</returns>
        public List<OrdenServicio> ObtenerTodos()
        {
            List<OrdenServicio> ordenes = new List<OrdenServicio>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdOrdenServicio, IdCliente, IdEquipo, IdTecnico,
                           FechaHoraInicio, FechaHoraFin, Diagnostico,
                           DescripcionTrabajo, Estado, Subtotal, Impuesto,
                           Total, FechaCreacion
                    FROM OrdenesServicio
                    ORDER BY IdOrdenServicio DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        OrdenServicio orden = new OrdenServicio
                        {
                            IdOrdenServicio = reader.GetInt32(0),
                            IdCliente = reader.GetInt32(1),
                            IdEquipo = reader.GetInt32(2),
                            IdTecnico = reader.GetInt32(3),
                            FechaHoraInicio = reader.GetDateTime(4),
                            FechaHoraFin = reader.GetDateTime(5),
                            Diagnostico = reader.GetString(6),
                            DescripcionTrabajo = reader.IsDBNull(7)
                                ? null
                                : reader.GetString(7),
                            Estado = Enum.Parse<EstadoOrdenServicio>(
                                reader.GetString(8)),
                            Subtotal = reader.GetDecimal(9),
                            Impuesto = reader.GetDecimal(10),
                            Total = reader.GetDecimal(11),
                            FechaCreacion = reader.GetDateTime(12)
                        };

                        ordenes.Add(orden);
                    }
                }
            }

            return ordenes;
        }

        /// <summary>
        /// Obtiene una orden mediante su identificador.
        /// </summary>
        /// <param name="id">Identificador de la orden.</param>
        /// <returns>Orden encontrada o null si no existe.</returns>
        public OrdenServicio? ObtenerPorId(int id)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdOrdenServicio, IdCliente, IdEquipo, IdTecnico,
                           FechaHoraInicio, FechaHoraFin, Diagnostico,
                           DescripcionTrabajo, Estado, Subtotal, Impuesto,
                           Total, FechaCreacion
                    FROM OrdenesServicio
                    WHERE IdOrdenServicio = @IdOrdenServicio;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int).Value = id;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new OrdenServicio
                            {
                                IdOrdenServicio = reader.GetInt32(0),
                                IdCliente = reader.GetInt32(1),
                                IdEquipo = reader.GetInt32(2),
                                IdTecnico = reader.GetInt32(3),
                                FechaHoraInicio = reader.GetDateTime(4),
                                FechaHoraFin = reader.GetDateTime(5),
                                Diagnostico = reader.GetString(6),
                                DescripcionTrabajo = reader.IsDBNull(7)
                                    ? null
                                    : reader.GetString(7),
                                Estado = Enum.Parse<EstadoOrdenServicio>(
                                    reader.GetString(8)),
                                Subtotal = reader.GetDecimal(9),
                                Impuesto = reader.GetDecimal(10),
                                Total = reader.GetDecimal(11),
                                FechaCreacion = reader.GetDateTime(12)
                            };
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Obtiene los detalles asociados a una orden.
        /// </summary>
        /// <param name="idOrdenServicio">Identificador de la orden.</param>
        /// <returns>Lista de detalles de la orden.</returns>
        public List<DetalleOrdenServicio> ObtenerDetalles(int idOrdenServicio)
        {
            List<DetalleOrdenServicio> detalles = new List<DetalleOrdenServicio>();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT IdDetalle, IdOrdenServicio, IdServicio,
                           IdRefaccion, Descripcion, Cantidad,
                           PrecioUnitario, Subtotal
                    FROM DetallesOrdenServicio
                    WHERE IdOrdenServicio = @IdOrdenServicio
                    ORDER BY IdDetalle;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                        .Value = idOrdenServicio;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DetalleOrdenServicio detalle = new DetalleOrdenServicio
                            {
                                IdDetalle = reader.GetInt32(0),
                                IdOrdenServicio = reader.GetInt32(1),
                                IdServicio = reader.IsDBNull(2)
                                    ? null
                                    : reader.GetInt32(2),
                                IdRefaccion = reader.IsDBNull(3)
                                    ? null
                                    : reader.GetInt32(3),
                                Descripcion = reader.GetString(4),
                                Cantidad = reader.GetInt32(5),
                                PrecioUnitario = reader.GetDecimal(6),
                                Subtotal = reader.GetDecimal(7)
                            };

                            detalles.Add(detalle);
                        }
                    }
                }
            }

            return detalles;
        }


        /// <summary>
        /// Comprueba si un técnico tiene otra orden en un horario determinado.
        /// </summary>
        /// <param name="idTecnico">Identificador del técnico.</param>
        /// <param name="fechaInicio">Fecha y hora de inicio.</param>
        /// <param name="fechaFin">Fecha y hora de finalización.</param>
        /// <returns>True si existe un conflicto de horario.</returns>
        public bool ExisteConflictoHorario(
            int idTecnico,
            DateTime fechaInicio,
            DateTime fechaFin)
        {
            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT COUNT(1)
            FROM OrdenesServicio
            WHERE IdTecnico = @IdTecnico
              AND Estado NOT IN ('Cancelada', 'Finalizada')
              AND @FechaInicio < FechaHoraFin
              AND @FechaFin > FechaHoraInicio;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdTecnico", SqlDbType.Int)
                        .Value = idTecnico;

                    command.Parameters.Add("@FechaInicio", SqlDbType.DateTime2)
                        .Value = fechaInicio;

                    command.Parameters.Add("@FechaFin", SqlDbType.DateTime2)
                        .Value = fechaFin;

                    int conflictos = Convert.ToInt32(command.ExecuteScalar());

                    return conflictos > 0;
                }
            }
        }


        /// <summary>
        /// Registra una orden, sus detalles y los movimientos de inventario
        /// dentro de una misma transacción.
        /// </summary>
        /// <param name="orden">Datos generales de la orden.</param>
        /// <param name="detalles">Servicios y refacciones asociados.</param>
        /// <returns>Identificador de la orden registrada.</returns>
        public int Agregar(
            OrdenServicio orden,
            List<DetalleOrdenServicio> detalles)
        {
            if (detalles == null || detalles.Count == 0)
            {
                throw new ArgumentException(
                    "La orden debe contener al menos un detalle.");
            }

            if (orden.FechaHoraFin <= orden.FechaHoraInicio)
            {
                throw new ArgumentException(
                    "La fecha final debe ser posterior a la fecha inicial.");
            }

            decimal subtotalCalculado = 0;

            foreach (DetalleOrdenServicio detalle in detalles)
            {
                if (detalle.Cantidad <= 0 || detalle.PrecioUnitario < 0)
                {
                    throw new ArgumentException(
                        "Las cantidades deben ser positivas y los precios no pueden ser negativos.");
                }

                bool tieneServicio = detalle.IdServicio.HasValue;
                bool tieneRefaccion = detalle.IdRefaccion.HasValue;

                if (tieneServicio == tieneRefaccion)
                {
                    throw new ArgumentException(
                        "Cada detalle debe corresponder a un servicio o una refacción, pero no a ambos.");
                }

                detalle.Subtotal = Math.Round(
                    detalle.Cantidad * detalle.PrecioUnitario, 2);

                subtotalCalculado += detalle.Subtotal;
            }

            subtotalCalculado = Math.Round(subtotalCalculado, 2);

            if (orden.Impuesto < 0)
            {
                throw new ArgumentException(
                    "El impuesto no puede ser negativo.");
            }

            decimal totalCalculado = Math.Round(
                subtotalCalculado + orden.Impuesto, 2);

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int idOrden;

                        // 1. Registrar la orden.
                        string insertarOrden = @"
                    INSERT INTO OrdenesServicio
                    (IdCliente, IdEquipo, IdTecnico, FechaHoraInicio,
                     FechaHoraFin, Diagnostico, DescripcionTrabajo,
                     Estado, Subtotal, Impuesto, Total, FechaCreacion)
                    VALUES
                    (@IdCliente, @IdEquipo, @IdTecnico, @FechaHoraInicio,
                     @FechaHoraFin, @Diagnostico, @DescripcionTrabajo,
                     @Estado, @Subtotal, @Impuesto, @Total, @FechaCreacion);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand command = new SqlCommand(
                            insertarOrden, connection, transaction))
                        {
                            command.Parameters.Add("@IdCliente", SqlDbType.Int)
                                .Value = orden.IdCliente;

                            command.Parameters.Add("@IdEquipo", SqlDbType.Int)
                                .Value = orden.IdEquipo;

                            command.Parameters.Add("@IdTecnico", SqlDbType.Int)
                                .Value = orden.IdTecnico;

                            command.Parameters.Add("@FechaHoraInicio", SqlDbType.DateTime2)
                                .Value = orden.FechaHoraInicio;

                            command.Parameters.Add("@FechaHoraFin", SqlDbType.DateTime2)
                                .Value = orden.FechaHoraFin;

                            command.Parameters.Add("@Diagnostico", SqlDbType.NVarChar, 500)
                                .Value = orden.Diagnostico;

                            command.Parameters.Add("@DescripcionTrabajo", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(orden.DescripcionTrabajo)
                                    ? DBNull.Value
                                    : orden.DescripcionTrabajo;

                            command.Parameters.Add("@Estado", SqlDbType.NVarChar, 20)
                                .Value = orden.Estado.ToString();

                            SqlParameter parametroSubtotal =
                                command.Parameters.Add("@Subtotal", SqlDbType.Decimal);
                            parametroSubtotal.Precision = 12;
                            parametroSubtotal.Scale = 2;
                            parametroSubtotal.Value = subtotalCalculado;

                            SqlParameter parametroImpuesto =
                                command.Parameters.Add("@Impuesto", SqlDbType.Decimal);
                            parametroImpuesto.Precision = 12;
                            parametroImpuesto.Scale = 2;
                            parametroImpuesto.Value = orden.Impuesto;

                            SqlParameter parametroTotal =
                                command.Parameters.Add("@Total", SqlDbType.Decimal);
                            parametroTotal.Precision = 12;
                            parametroTotal.Scale = 2;
                            parametroTotal.Value = totalCalculado;

                            command.Parameters.Add("@FechaCreacion", SqlDbType.DateTime2)
                                .Value = orden.FechaCreacion == default
                                    ? DateTime.Now
                                    : orden.FechaCreacion;

                            idOrden = Convert.ToInt32(command.ExecuteScalar());
                        }

                        // 2. Registrar los detalles de la orden.
                        foreach (DetalleOrdenServicio detalle in detalles)
                        {
                            string insertarDetalle = @"
                        INSERT INTO DetallesOrdenServicio
                        (IdOrdenServicio, IdServicio, IdRefaccion,
                         Descripcion, Cantidad, PrecioUnitario, Subtotal)
                        VALUES
                        (@IdOrdenServicio, @IdServicio, @IdRefaccion,
                         @Descripcion, @Cantidad, @PrecioUnitario, @Subtotal);";

                            using (SqlCommand command = new SqlCommand(
                                insertarDetalle, connection, transaction))
                            {
                                command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                                    .Value = idOrden;

                                object idServicio = detalle.IdServicio.HasValue
                                    ? detalle.IdServicio.Value
                                    : DBNull.Value;

                                object idRefaccion = detalle.IdRefaccion.HasValue
                                    ? detalle.IdRefaccion.Value
                                    : DBNull.Value;

                                command.Parameters.Add("@IdServicio", SqlDbType.Int)
                                    .Value = idServicio;

                                command.Parameters.Add("@IdRefaccion", SqlDbType.Int)
                                    .Value = idRefaccion;

                                command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 300)
                                    .Value = detalle.Descripcion;

                                command.Parameters.Add("@Cantidad", SqlDbType.Int)
                                    .Value = detalle.Cantidad;

                                SqlParameter parametroPrecio =
                                    command.Parameters.Add("@PrecioUnitario", SqlDbType.Decimal);
                                parametroPrecio.Precision = 12;
                                parametroPrecio.Scale = 2;
                                parametroPrecio.Value = detalle.PrecioUnitario;

                                SqlParameter parametroDetalleSubtotal =
                                    command.Parameters.Add("@Subtotal", SqlDbType.Decimal);
                                parametroDetalleSubtotal.Precision = 12;
                                parametroDetalleSubtotal.Scale = 2;
                                parametroDetalleSubtotal.Value = detalle.Subtotal;

                                command.ExecuteNonQuery();
                            }

                            // 3. Descontar existencias si el detalle es una refacción.
                            if (detalle.IdRefaccion.HasValue)
                            {
                                int stockActual;

                                string consultarStock = @"
                            SELECT Stock
                            FROM Refacciones WITH (UPDLOCK, HOLDLOCK)
                            WHERE IdRefaccion = @IdRefaccion
                              AND Activo = 1;";

                                using (SqlCommand command = new SqlCommand(
                                    consultarStock, connection, transaction))
                                {
                                    command.Parameters.Add("@IdRefaccion", SqlDbType.Int)
                                        .Value = detalle.IdRefaccion.Value;

                                    object? resultado = command.ExecuteScalar();

                                    if (resultado == null || resultado == DBNull.Value)
                                    {
                                        throw new InvalidOperationException(
                                            "La refacción no existe o está desactivada.");
                                    }

                                    stockActual = Convert.ToInt32(resultado);
                                }

                                if (stockActual < detalle.Cantidad)
                                {
                                    throw new InvalidOperationException(
                                        $"Existencias insuficientes para {detalle.Descripcion}. " +
                                        $"Disponibles: {stockActual}. Solicitadas: {detalle.Cantidad}.");
                                }

                                int nuevoStock = stockActual - detalle.Cantidad;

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
                                        .Value = detalle.IdRefaccion.Value;

                                    command.ExecuteNonQuery();
                                }

                                // 4. Registrar el movimiento de salida.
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
                                        .Value = detalle.IdRefaccion.Value;

                                    command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                                        .Value = idOrden;

                                    command.Parameters.Add("@TipoMovimiento", SqlDbType.NVarChar, 20)
                                        .Value = TipoMovimientoInventario.Salida.ToString();

                                    command.Parameters.Add("@Cantidad", SqlDbType.Int)
                                        .Value = detalle.Cantidad;

                                    command.Parameters.Add("@Motivo", SqlDbType.NVarChar, 250)
                                        .Value = $"Uso de refacción en orden de servicio #{idOrden}";

                                    command.Parameters.Add("@FechaMovimiento", SqlDbType.DateTime)
                                        .Value = DateTime.Now;

                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        // 5. Confirmar todas las operaciones.
                        transaction.Commit();

                        return idOrden;
                    }
                    catch
                    {
                        // Si algo falla, deshacer todos los cambios.
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }



        /// <summary>
        /// Actualiza el estado de una orden y restaura las refacciones
        /// al inventario cuando la orden es cancelada.
        /// Todas las operaciones se ejecutan dentro de una transacción.
        /// </summary>
        /// <param name="idOrdenServicio">Identificador de la orden.</param>
        /// <param name="estado">Nuevo estado solicitado.</param>
        public void ActualizarEstado(
            int idOrdenServicio,
            EstadoOrdenServicio estado)
        {
            if (!Enum.IsDefined(typeof(EstadoOrdenServicio), estado))
            {
                throw new ArgumentException("El estado indicado no es válido.");
            }

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Consultar y bloquear la orden.
                        string consultarEstado = @"
                            SELECT Estado
                            FROM OrdenesServicio WITH (UPDLOCK, HOLDLOCK)
                            WHERE IdOrdenServicio = @IdOrdenServicio;";

                        EstadoOrdenServicio estadoActual;

                        using (SqlCommand command = new SqlCommand(
                            consultarEstado, connection, transaction))
                        {
                            command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                                .Value = idOrdenServicio;

                            object? resultado = command.ExecuteScalar();

                            if (resultado == null || resultado == DBNull.Value)
                            {
                                throw new InvalidOperationException(
                                    "No se encontró la orden de servicio.");
                            }

                            estadoActual = Enum.Parse<EstadoOrdenServicio>(
                                resultado.ToString()!);
                        }

                        // 2. Validar la transición de estado.
                        bool transicionPermitida =
                            (estadoActual == EstadoOrdenServicio.Pendiente &&
                                (estado == EstadoOrdenServicio.EnProceso ||
                                 estado == EstadoOrdenServicio.Cancelada))
                            ||
                            (estadoActual == EstadoOrdenServicio.EnProceso &&
                                (estado == EstadoOrdenServicio.Finalizada ||
                                 estado == EstadoOrdenServicio.Cancelada));

                        if (!transicionPermitida)
                        {
                            throw new InvalidOperationException(
                                $"No se permite cambiar una orden de " +
                                $"{estadoActual} a {estado}.");
                        }

                        // 3. Si se cancela, recuperar las refacciones utilizadas.
                        if (estado == EstadoOrdenServicio.Cancelada)
                        {
                            List<(int IdRefaccion, int Cantidad)> refacciones =
                                new List<(int IdRefaccion, int Cantidad)>();

                            string consultarDetalles = @"
                                SELECT IdRefaccion, Cantidad
                                FROM DetallesOrdenServicio
                                WHERE IdOrdenServicio = @IdOrdenServicio
                                  AND IdRefaccion IS NOT NULL;";

                            using (SqlCommand command = new SqlCommand(
                                consultarDetalles, connection, transaction))
                            {
                                command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                                    .Value = idOrdenServicio;

                                using (SqlDataReader reader = command.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        refacciones.Add((
                                            reader.GetInt32(0),
                                            reader.GetInt32(1)));
                                    }
                                }
                            }

                            // 4. Devolver cada refacción al inventario.
                            foreach (var refaccion in refacciones)
                            {
                                string actualizarStock = @"
                                    UPDATE Refacciones
                                    SET Stock = Stock + @Cantidad
                                    WHERE IdRefaccion = @IdRefaccion;";

                                using (SqlCommand command = new SqlCommand(
                                    actualizarStock, connection, transaction))
                                {
                                    command.Parameters.Add("@IdRefaccion", SqlDbType.Int)
                                        .Value = refaccion.IdRefaccion;

                                    command.Parameters.Add("@Cantidad", SqlDbType.Int)
                                        .Value = refaccion.Cantidad;

                                    int filas = command.ExecuteNonQuery();

                                    if (filas == 0)
                                    {
                                        throw new InvalidOperationException(
                                            "No se encontró una refacción para restaurar.");
                                    }
                                }

                                // 5. Registrar el movimiento de entrada.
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
                                        .Value = refaccion.IdRefaccion;

                                    command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                                        .Value = idOrdenServicio;

                                    command.Parameters.Add("@TipoMovimiento", SqlDbType.NVarChar, 20)
                                        .Value = TipoMovimientoInventario.Entrada.ToString();

                                    command.Parameters.Add("@Cantidad", SqlDbType.Int)
                                        .Value = refaccion.Cantidad;

                                    command.Parameters.Add("@Motivo", SqlDbType.NVarChar, 250)
                                        .Value = $"Devolución por cancelación de la orden #{idOrdenServicio}";

                                    command.Parameters.Add("@FechaMovimiento", SqlDbType.DateTime)
                                        .Value = DateTime.Now;

                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        // 6. Actualizar el estado de la orden.
                        string actualizarEstado = @"
                            UPDATE OrdenesServicio
                            SET Estado = @Estado
                            WHERE IdOrdenServicio = @IdOrdenServicio;";

                        using (SqlCommand command = new SqlCommand(
                            actualizarEstado, connection, transaction))
                        {
                            command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                                .Value = idOrdenServicio;

                            command.Parameters.Add("@Estado", SqlDbType.NVarChar, 20)
                                .Value = estado.ToString();

                            command.ExecuteNonQuery();
                        }

                        // 7. Confirmar todos los cambios.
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


        /// <summary>
        /// Obtiene las órdenes con los datos de clientes, equipos y técnicos,
        /// aplicando filtros por texto, estado y fechas.
        /// </summary>
        /// <param name="texto">Número de orden o nombre del cliente.</param>
        /// <param name="estado">Estado seleccionado o vacío para todos.</param>
        /// <param name="desde">Fecha inicial del filtro.</param>
        /// <param name="hasta">Fecha final del filtro.</param>
        /// <returns>Tabla con las órdenes que cumplen los filtros.</returns>
        public DataTable ObtenerOrdenesConsulta(
            string texto,
            string estado,
            DateTime desde,
            DateTime hasta)
        {
            DataTable tabla = new DataTable();

            if (desde.Date > hasta.Date)
            {
                throw new ArgumentException(
                    "La fecha inicial no puede ser posterior a la fecha final.");
            }

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        o.IdOrdenServicio,
                        CONCAT(c.Nombre, ' ', c.Apellidos) AS Cliente,
                        CONCAT(e.Marca, ' ', e.Modelo) AS Equipo,
                        CONCAT(t.Nombre, ' ', t.Apellidos) AS Tecnico,
                        o.FechaHoraInicio,
                        o.FechaHoraFin,
                        o.Total,
                        o.Estado
                    FROM OrdenesServicio o
                    INNER JOIN Clientes c
                        ON o.IdCliente = c.IdCliente
                    INNER JOIN Equipos e
                        ON o.IdEquipo = e.IdEquipo
                    INNER JOIN Tecnicos t
                        ON o.IdTecnico = t.IdTecnico
                    WHERE
                        (
                            @Texto = ''
                            OR CAST(o.IdOrdenServicio AS NVARCHAR(20))
                                LIKE '%' + @Texto + '%'
                            OR CONCAT(c.Nombre, ' ', c.Apellidos)
                                LIKE '%' + @Texto + '%'
                        )
                        AND (@Estado = '' OR o.Estado = @Estado)
                        AND o.FechaHoraInicio >= @Desde
                        AND o.FechaHoraInicio < DATEADD(DAY, 1, @Hasta)
                    ORDER BY o.IdOrdenServicio DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Texto", SqlDbType.NVarChar, 150)
                        .Value = texto.Trim();

                    command.Parameters.Add("@Estado", SqlDbType.NVarChar, 20)
                        .Value = estado;

                    command.Parameters.Add("@Desde", SqlDbType.Date)
                        .Value = desde.Date;

                    command.Parameters.Add("@Hasta", SqlDbType.Date)
                        .Value = hasta.Date;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(tabla);
                    }
                }
            }

            return tabla;
        }


        /// <summary>
        /// Obtiene la información general de una orden para mostrarla en su detalle.
        /// </summary>
        /// <param name="idOrdenServicio">Identificador de la orden.</param>
        /// <returns>Tabla con los datos generales de la orden.</returns>
        public DataTable ObtenerDatosGeneralesConsulta(int idOrdenServicio)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        o.IdOrdenServicio,
                        CONCAT(c.Nombre, ' ', c.Apellidos) AS Cliente,
                        CONCAT(e.Marca, ' ', e.Modelo) AS Equipo,
                        CONCAT(t.Nombre, ' ', t.Apellidos) AS Tecnico,
                        o.Estado,
                        o.Subtotal,
                        o.Impuesto,
                        o.Total
                    FROM OrdenesServicio o
                    INNER JOIN Clientes c
                        ON o.IdCliente = c.IdCliente
                    INNER JOIN Equipos e
                        ON o.IdEquipo = e.IdEquipo
                    INNER JOIN Tecnicos t
                        ON o.IdTecnico = t.IdTecnico
                    WHERE o.IdOrdenServicio = @IdOrdenServicio;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@IdOrdenServicio", SqlDbType.Int)
                        .Value = idOrdenServicio;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(tabla);
                    }
                }
            }

            return tabla;
        }


        /// <summary>
        /// Obtiene las órdenes programadas dentro de un periodo,
        /// opcionalmente filtradas por técnico.
        /// </summary>
        /// <param name="fechaInicio">Inicio del periodo.</param>
        /// <param name="fechaFin">Fin exclusivo del periodo.</param>
        /// <param name="idTecnico">Identificador del técnico o null para todos.</param>
        /// <returns>Tabla con las órdenes programadas.</returns>
        public DataTable ObtenerAgenda(
            DateTime fechaInicio,
            DateTime fechaFin,
            int? idTecnico)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection connection = _databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        o.IdOrdenServicio,
                        o.IdTecnico,
                        CONCAT(t.Nombre, ' ', t.Apellidos) AS Tecnico,
                        CONCAT(c.Nombre, ' ', c.Apellidos) AS Cliente,
                        CONCAT(e.Marca, ' ', e.Modelo) AS Equipo,
                        o.FechaHoraInicio,
                        o.FechaHoraFin,
                        o.Estado
                    FROM OrdenesServicio o
                    INNER JOIN Tecnicos t
                        ON o.IdTecnico = t.IdTecnico
                    INNER JOIN Clientes c
                        ON o.IdCliente = c.IdCliente
                    INNER JOIN Equipos e
                        ON o.IdEquipo = e.IdEquipo
                    WHERE o.FechaHoraInicio < @FechaFin
                      AND o.FechaHoraFin > @FechaInicio
                      AND (@IdTecnico IS NULL OR o.IdTecnico = @IdTecnico)
                    ORDER BY o.FechaHoraInicio;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FechaInicio", SqlDbType.DateTime2)
                        .Value = fechaInicio;

                    command.Parameters.Add("@FechaFin", SqlDbType.DateTime2)
                        .Value = fechaFin;

                    command.Parameters.Add("@IdTecnico", SqlDbType.Int)
                        .Value = idTecnico.HasValue
                            ? idTecnico.Value
                            : DBNull.Value;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(tabla);
                    }
                }
            }

            return tabla;
        }

    }
}