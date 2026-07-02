using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PtlWallet.Application.Abstractions;

namespace PtlWallet.Ecb;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEcbIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<EcbOptions>(configuration.GetSection(EcbOptions.SectionName));
        services.AddHttpClient<IExchangeRateProvider, EcbExchangeRateClient>();

        return services;
    }
}
