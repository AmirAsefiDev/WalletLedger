using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ledger.Infrastructure.Persistence.Dapper;
using Ledger.Application.Common.Interfaces.Data;

namespace Ledger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();


        return services;
    }
}