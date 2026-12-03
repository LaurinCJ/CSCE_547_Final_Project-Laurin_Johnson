using Microsoft.Data.SqlClient;

namespace GameLibrary.Services.Data;

public sealed class DatabaseConnection
{
    private readonly string connectionString;

    public DatabaseConnection(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public SqlConnection CreateConnection() => new(connectionString);
}
