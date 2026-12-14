using System.Data;
using System.Data.Common;

namespace Ledger.Application.Common.Interfaces.Data;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}