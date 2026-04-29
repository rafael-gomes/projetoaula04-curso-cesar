using ReembolsoExpress.Api.Data;
using ReembolsoExpress.Api.Repositories;
using ReembolsoExpress.Api.Repositories.Interfaces;
using ReembolsoExpress.Api.Services;
using ReembolsoExpress.Api.Services.Interfaces;

namespace ReembolsoExpress.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<DbConnectionFactory>();

        services.AddScoped<IDespesaRepository, DespesaRepository>();
        services.AddScoped<IDespesaService, DespesaService>();
    }
}