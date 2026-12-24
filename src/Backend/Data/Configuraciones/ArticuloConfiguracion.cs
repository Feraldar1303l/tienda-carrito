using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionTiendas.Data.Configuraciones;

internal sealed class ArticuloConfiguracion : IEntityTypeConfiguration<Articulo>
{
    public void Configure(EntityTypeBuilder<Articulo> tabla)
    {
        tabla.ToTable("Articulos", t => t.HasCheckConstraint("CK_Articulos_Precio", "[Precio] > 0"));
        tabla.HasKey(a => a.IdArticulo);
        tabla.Ignore(a => a.StockTotal);

        tabla.Property(a => a.Codigo).HasMaxLength(30);
        tabla.Property(a => a.Descripcion).HasMaxLength(200);
        tabla.Property(a => a.Precio).HasPrecision(12, 2);
        tabla.Property(a => a.ImagenUrl).HasMaxLength(500);
        tabla.Property(a => a.FechaRegistro).HasDefaultValueSql("SYSUTCDATETIME()");
        tabla.Property(a => a.Activo).HasDefaultValue(true);

        tabla.HasIndex(a => a.Codigo).IsUnique().HasDatabaseName("UX_Articulos_Codigo");
    }
}
