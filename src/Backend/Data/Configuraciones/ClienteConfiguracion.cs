using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionTiendas.Data.Configuraciones;

internal sealed class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> tabla)
    {
        tabla.ToTable("Clientes", t => t.HasCheckConstraint("CK_Clientes_Rol", "[Rol] IN ('Cliente', 'Administrador')"));
        tabla.HasKey(c => c.IdCliente);

        tabla.Property(c => c.Nombre).HasMaxLength(100);
        tabla.Property(c => c.Apellidos).HasMaxLength(150);
        tabla.Property(c => c.Direccion).HasMaxLength(250);
        tabla.Property(c => c.Correo).HasMaxLength(254);
        tabla.Property(c => c.ContrasenaHash).HasMaxLength(256);
        tabla.Property(c => c.Rol).HasConversion<string>().HasColumnType("varchar(20)").HasDefaultValue(RolCliente.Cliente);
        tabla.Property(c => c.FechaRegistro).HasDefaultValueSql("SYSUTCDATETIME()");
        tabla.Property(c => c.Activo).HasDefaultValue(true);

        tabla.HasIndex(c => c.Correo).IsUnique().HasDatabaseName("UX_Clientes_Correo");
    }
}
