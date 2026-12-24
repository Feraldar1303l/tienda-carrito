using GestionTiendas.Business.Repositorios;
using GestionTiendas.Data.Inicializacion;
using GestionTiendas.Data.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GestionTiendas.Data;

public static class RegistroDatos
{
    public static IServiceCollection AddData(this IServiceCollection services, string cadenaConexion)
    {
        services.AddDbContext<GestionTiendasContext>(o => o.UseSqlServer(cadenaConexion));

        services.AddScoped<IUnidadTrabajo, UnidadTrabajo>();
        services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        services.AddScoped<ITiendaRepositorio, TiendaRepositorio>();
        services.AddScoped<IArticuloRepositorio, ArticuloRepositorio>();
        services.AddScoped<IInventarioRepositorio, InventarioRepositorio>();
        services.AddScoped<ICarritoRepositorio, CarritoRepositorio>();
        services.AddScoped<ICompraRepositorio, CompraRepositorio>();
        services.AddScoped<IPanelRepositorio, PanelRepositorio>();
        services.AddScoped<InicializadorBaseDatos>();

        return services;
    }
}
