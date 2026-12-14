using System.Data;
using System.Data.Common;

namespace Wallet.Application.Common.Interfaces.Persistence.Data;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}