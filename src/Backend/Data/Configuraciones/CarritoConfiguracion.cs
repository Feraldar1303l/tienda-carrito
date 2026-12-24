using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionTiendas.Data.Configuraciones;

internal sealed class CarritoConfiguracion : IEntityTypeConfiguration<Carrito>
{
    public void Configure(EntityTypeBuilder<Carrito> tabla)
    {
        tabla.ToTable("Carritos");
        tabla.HasKey(c => c.IdCarrito);
        tabla.Ignore(c => c.Total);

        tabla.Property(c => c.FechaActualizacion).HasDefaultValueSql("SYSUTCDATETIME()");
        tabla.Property(c => c.Version).IsRowVersion();

        tabla.HasOne(c => c.Cliente).WithOne(c => c.Carrito)
            .HasForeignKey<Carrito>(c => c.IdCliente).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Carritos_Clientes");

        tabla.HasIndex(c => c.IdCliente).IsUnique().HasDatabaseName("UX_Carritos_IdCliente");
    }
}

internal sealed class CarritoDetalleConfiguracion : IEntityTypeConfiguration<CarritoDetalle>
{
    public void Configure(EntityTypeBuilder<CarritoDetalle> tabla)
    {
        tabla.ToTable("CarritoDetalles", t => t.HasCheckConstraint("CK_CarritoDetalles_Cantidad", "[Cantidad] > 0"));
        tabla.HasKey(d => d.IdCarritoDetalle);
        tabla.Ignore(d => d.Subtotal);

        tabla.HasOne(d => d.Carrito).WithMany(c => c.Detalles)
            .HasForeignKey(d => d.IdCarrito).OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_CarritoDetalles_Carritos");

        tabla.HasOne(d => d.Inventario).WithMany()
            .HasForeignKey(d => new { d.IdTienda, d.IdArticulo }).OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_CarritoDetalles_TiendaArticulo");

        tabla.HasIndex(d => new { d.IdCarrito, d.IdTienda, d.IdArticulo }).IsUnique()
            .HasDatabaseName("UX_CarritoDetalles_Articulo");
        tabla.HasIndex(d => new { d.IdTienda, d.IdArticulo })
            .HasDatabaseName("IX_CarritoDetalles_TiendaArticulo");
    }
}
