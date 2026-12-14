using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Wallet.Application.Common.Interfaces.Persistence.Data;


namespace Wallet.Infrastructure.Persistence.Dapper;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("WalletDb") ??
                            throw new ArgumentNullException("Connection string 'WalletDb' not found.");
    }

    public DbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}