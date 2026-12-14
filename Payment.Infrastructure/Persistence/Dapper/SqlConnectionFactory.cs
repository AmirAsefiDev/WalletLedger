using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Payment.Application.Common.Interfaces.Data;

namespace Payment.Infrastructure.Persistence.Dapper;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("PaymentDb") ??
                            throw new ArgumentNullException("Connection string 'PaymentDb' not found.");
    }

    public DbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}