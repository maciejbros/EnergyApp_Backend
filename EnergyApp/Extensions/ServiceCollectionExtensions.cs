using BLL.Services;
using DAL.Http;
using DAL.Repositories;
using IBLL;
using IDAL;

namespace EnergyApp.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddHttpClient<CarbonIntensityClient>();

        services.AddScoped<ICarbonIntensityRepository, CarbonIntensityRepository>();

        services.AddScoped<IEnergyMixService, EnergyMixService>();
        services.AddScoped<IChargingService, ChargingService>();

        return services;
    }
}