using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Common.Interfaces.Data;
using Payment.Application.Common.Interfaces.Infrastructure.Providers;
using Payment.Application.Common.Interfaces.Persistence;
using Payment.Infrastructure.Persistence.Dapper;
using Payment.Infrastructure.Persistence.Repositories;
using Payment.Infrastructure.Providers;

namespace Payment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddSingleton<IFakePaymentProvider, FakePaymentProvider>();

        return services;
    }
}