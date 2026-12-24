using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GestionTiendas.Data;

public class GestionTiendasContext(DbContextOptions<GestionTiendasContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Tienda> Tiendas => Set<Tienda>();
    public DbSet<Articulo> Articulos => Set<Articulo>();
    public DbSet<TiendaArticulo> TiendaArticulo => Set<TiendaArticulo>();
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<CarritoDetalle> CarritoDetalles => Set<CarritoDetalle>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<CompraDetalle> CompraDetalles => Set<CompraDetalle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestionTiendasContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder configuracion) =>
        configuracion.Properties<DateTime>().HaveConversion<FechaUtcConverter>().HaveColumnType("datetime2(3)");

    private sealed class FechaUtcConverter() : ValueConverter<DateTime, DateTime>(
        fecha => fecha,
        fecha => DateTime.SpecifyKind(fecha, DateTimeKind.Utc));
}
