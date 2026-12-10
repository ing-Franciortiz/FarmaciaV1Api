using FarmaciaV1Api.Modules.Categorias.Repositories;
using FarmaciaV1Api.Modules.Categorias.Services;

namespace FarmaciaV1Api.Modules.Categorias;

public static class CategoriasModule
{
    public static IServiceCollection AddCategoriasModule(this IServiceCollection services)
    {
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<ICategoriaService, CategoriaService>();

        return services;
    }
}
