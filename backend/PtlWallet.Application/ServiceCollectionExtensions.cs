using Microsoft.Extensions.DependencyInjection;
using PtlWallet.Application.ExchangeRates;
using PtlWallet.Application.Wallets;

namespace PtlWallet.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<WalletService>();
        services.AddScoped<ExchangeRateImportService>();
        services.AddScoped<IBalanceModificationStrategy, AddFundsStrategy>();
        services.AddScoped<IBalanceModificationStrategy, SubtractFundsStrategy>();
        services.AddScoped<IBalanceModificationStrategy, ForceSubtractFundsStrategy>();

        return services;
    }
}
