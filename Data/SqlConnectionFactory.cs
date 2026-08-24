using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using ProductManagementTest.Options;

namespace ProductManagementTest.Data;

public sealed class SqlConnectionFactory(IOptions<SqlServerOptions> options)
{
    private readonly string _connectionString = options.Value.ConnectionString;

    public SqlConnection CreateConnection() => new(_connectionString);
}
