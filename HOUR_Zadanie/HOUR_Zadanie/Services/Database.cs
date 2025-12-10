namespace HOUR_Zadanie.Services
{
    using Microsoft.Extensions.Configuration;
    using System.Data;
    using Microsoft.Data.SqlClient;

    public class Database
    {
        private readonly string _connectionString;
        public Database(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=aspnet-WebApplica71d622;Trusted_Connection=True;MultipleActiveResultSets=true";
        }
        public SqlConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
