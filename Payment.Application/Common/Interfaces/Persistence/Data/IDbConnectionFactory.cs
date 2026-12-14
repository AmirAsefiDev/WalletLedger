using System.Data;
using System.Data.Common;

namespace Payment.Application.Common.Interfaces.Data;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}