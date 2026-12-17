using System.Data;
using System.Data.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using Ledger.Application.Common.Interfaces.Persistence.Data;

namespace Ledger.Infrastructure.Persistence.Dapper;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LedgerDb") ??
                            throw new ArgumentNullException("Connection string 'LedgerDb' not found.");
    }

    public DbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}