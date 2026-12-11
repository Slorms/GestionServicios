using GestionServicios.Data.Connection;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestionServicios.Data.Repositories
{
    public class ImportacionCsvRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public ImportacionCsvRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public void RegistrarImportacion(
            string nombreArchivo,
            int totalFilas,
            int filasValidas,
            int insertadas,
            int actualizadas,
            int filasConError,
            List<string> errores)
        {
            using SqlConnection connection =
                _databaseConnection.GetConnection();

            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string consulta = @"
                    INSERT INTO ImportacionesCSV
                    (NombreArchivo, TotalFilas, FilasValidas,
                     Insertadas, Actualizadas, FilasConError)
                    OUTPUT INSERTED.IdImportacion
                    VALUES
                    (@NombreArchivo, @TotalFilas, @FilasValidas,
                     @Insertadas, @Actualizadas, @FilasConError);";

                int idImportacion;

                using (SqlCommand command = new SqlCommand(
                    consulta, connection, transaction))
                {
                    command.Parameters.Add(
                        "@NombreArchivo", SqlDbType.NVarChar, 255).Value =
                        Path.GetFileName(nombreArchivo);

                    command.Parameters.Add(
                        "@TotalFilas", SqlDbType.Int).Value = totalFilas;

                    command.Parameters.Add(
                        "@FilasValidas", SqlDbType.Int).Value = filasValidas;

                    command.Parameters.Add(
                        "@Insertadas", SqlDbType.Int).Value = insertadas;

                    command.Parameters.Add(
                        "@Actualizadas", SqlDbType.Int).Value = actualizadas;

                    command.Parameters.Add(
                        "@FilasConError", SqlDbType.Int).Value = filasConError;

                    idImportacion = (int)command.ExecuteScalar()!;
                }

                foreach (string error in errores)
                {
                    string insertarError = @"
                        INSERT INTO ErroresImportacionCSV
                        (IdImportacion, MensajeError)
                        VALUES (@IdImportacion, @MensajeError);";

                    using SqlCommand command = new SqlCommand(
                        insertarError, connection, transaction);

                    command.Parameters.Add(
                        "@IdImportacion", SqlDbType.Int).Value = idImportacion;

                    command.Parameters.Add(
                        "@MensajeError", SqlDbType.NVarChar, 500).Value =
                        error.Length > 500 ? error[..500] : error;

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
