using GestionServicios.Data.Connection;

namespace GestionServicios.Data.Repositories
{
    /// <summary>
    /// Comprueba la conectividad con SQL Server.
    /// </summary>
    public class DatabaseTestRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public DatabaseTestRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public bool TestConnection()
        {
            try
            {
                using var connection = _databaseConnection.GetConnection();
                connection.Open();

                return connection.State ==
                    System.Data.ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
    }
}