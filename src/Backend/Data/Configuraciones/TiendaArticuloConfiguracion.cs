using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionTiendas.Data.Configuraciones;

internal sealed class TiendaArticuloConfiguracion : IEntityTypeConfiguration<TiendaArticulo>
{
    public void Configure(EntityTypeBuilder<TiendaArticulo> tabla)
    {
        tabla.ToTable("TiendaArticulo", t => t.HasCheckConstraint("CK_TiendaArticulo_Stock", "[Stock] >= 0"));
        tabla.HasKey(i => new { i.IdTienda, i.IdArticulo });

        tabla.Property(i => i.FechaAsignacion).HasDefaultValueSql("SYSUTCDATETIME()");
        tabla.Property(i => i.Stock).HasDefaultValue(0);

        tabla.HasOne(i => i.Tienda).WithMany(t => t.Inventario)
            .HasForeignKey(i => i.IdTienda).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_TiendaArticulo_Tiendas");
        tabla.HasOne(i => i.Articulo).WithMany(a => a.Inventario)
            .HasForeignKey(i => i.IdArticulo).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_TiendaArticulo_Articulos");

        tabla.HasIndex(i => i.IdArticulo).HasDatabaseName("IX_TiendaArticulo_IdArticulo");
    }
}
