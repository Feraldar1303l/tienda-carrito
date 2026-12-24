using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionTiendas.Data.Configuraciones;

internal sealed class TiendaConfiguracion : IEntityTypeConfiguration<Tienda>
{
    public void Configure(EntityTypeBuilder<Tienda> tabla)
    {
        tabla.ToTable("Tiendas");
        tabla.HasKey(t => t.IdTienda);

        tabla.Property(t => t.Sucursal).HasMaxLength(100);
        tabla.Property(t => t.Direccion).HasMaxLength(250);
        tabla.Property(t => t.FechaRegistro).HasDefaultValueSql("SYSUTCDATETIME()");
        tabla.Property(t => t.Activo).HasDefaultValue(true);

        tabla.HasIndex(t => t.Sucursal).IsUnique().HasDatabaseName("UX_Tiendas_Sucursal");
    }
}
