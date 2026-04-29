using Microsoft.Data.Sqlite;

namespace ReembolsoExpress.Api.Data;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string não configurada.");
    }

    public SqliteConnection Criar() => new(_connectionString);
}