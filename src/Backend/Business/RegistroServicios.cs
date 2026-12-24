using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Servicios;
using GestionTiendas.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace GestionTiendas.Business;

public static class RegistroServicios
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<Cliente>, PasswordHasher<Cliente>>();

        services.AddScoped<IAutenticacionServicio, AutenticacionServicio>();
        services.AddScoped<IClienteServicio, ClienteServicio>();
        services.AddScoped<ITiendaServicio, TiendaServicio>();
        services.AddScoped<IArticuloServicio, ArticuloServicio>();
        services.AddScoped<IInventarioServicio, InventarioServicio>();
        services.AddScoped<ICarritoServicio, CarritoServicio>();
        services.AddScoped<ICompraServicio, CompraServicio>();
        services.AddScoped<IPanelServicio, PanelServicio>();

        return services;
    }
}
