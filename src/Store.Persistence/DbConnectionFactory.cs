using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace Store.Persistence;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public SqlConnection Create()
        => new SqlConnection(_connectionString);
}
