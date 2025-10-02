using HMS.Rates.API.Repositories.Implementations;
using HMS.Rates.API.Repositories.Interfaces;
using HMS.Rates.API.Services;
using HMS.Rates.API.Services.Interfaces;

namespace HMS.Rates.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRatesServices(this IServiceCollection services)
        {
            services.AddTransient<IRatesRepository, RatesRepository>();
            services.AddTransient<IRatesService, RatesService>();
            return services;
        }
    }
}






