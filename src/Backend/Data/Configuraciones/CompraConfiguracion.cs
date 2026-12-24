using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionTiendas.Data.Configuraciones;

internal sealed class CompraConfiguracion : IEntityTypeConfiguration<Compra>
{
    public void Configure(EntityTypeBuilder<Compra> tabla)
    {
        tabla.ToTable("Compras", t => t.HasCheckConstraint("CK_Compras_Total", "[Total] >= 0"));
        tabla.HasKey(c => c.IdCompra);

        tabla.Property(c => c.FechaCompra).HasDefaultValueSql("SYSUTCDATETIME()");
        tabla.Property(c => c.Total).HasPrecision(18, 2);

        tabla.HasOne(c => c.Cliente).WithMany(c => c.Compras)
            .HasForeignKey(c => c.IdCliente).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Compras_Clientes");

        tabla.HasIndex(c => new { c.IdCliente, c.FechaCompra }).HasDatabaseName("IX_Compras_IdCliente_FechaCompra");
        tabla.HasIndex(c => c.FechaCompra).HasDatabaseName("IX_Compras_FechaCompra");
    }
}

internal sealed class CompraDetalleConfiguracion : IEntityTypeConfiguration<CompraDetalle>
{
    public void Configure(EntityTypeBuilder<CompraDetalle> tabla)
    {
        tabla.ToTable("CompraDetalles", t =>
        {
            t.HasCheckConstraint("CK_CompraDetalles_Cantidad", "[Cantidad] > 0");
            t.HasCheckConstraint("CK_CompraDetalles_PrecioUnitario", "[PrecioUnitario] > 0");
        });
        tabla.HasKey(d => d.IdCompraDetalle);
        tabla.Ignore(d => d.Subtotal);

        tabla.Property(d => d.CodigoArticulo).HasMaxLength(30);
        tabla.Property(d => d.DescripcionArticulo).HasMaxLength(200);
        tabla.Property(d => d.NombreSucursal).HasMaxLength(100);
        tabla.Property(d => d.PrecioUnitario).HasPrecision(12, 2);

        tabla.HasOne(d => d.Compra).WithMany(c => c.Detalles)
            .HasForeignKey(d => d.IdCompra).OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_CompraDetalles_Compras");
        tabla.HasOne(d => d.Tienda).WithMany()
            .HasForeignKey(d => d.IdTienda).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_CompraDetalles_Tiendas");
        tabla.HasOne(d => d.Articulo).WithMany()
            .HasForeignKey(d => d.IdArticulo).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_CompraDetalles_Articulos");

        tabla.HasIndex(d => d.IdCompra).HasDatabaseName("IX_CompraDetalles_IdCompra");
        tabla.HasIndex(d => d.IdTienda).HasDatabaseName("IX_CompraDetalles_IdTienda");
        tabla.HasIndex(d => d.IdArticulo).HasDatabaseName("IX_CompraDetalles_IdArticulo");
    }
}
