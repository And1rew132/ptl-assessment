using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PtlWallet.Application.Abstractions;
using PtlWallet.Infrastructure.Persistence;

namespace PtlWallet.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<WalletDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("WalletDb")));

        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IExchangeRateRepository, ExchangeRateRepository>();

        return services;
    }
}
