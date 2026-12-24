using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GestionTiendas.Data;

internal sealed class ContextoEnDiseno : IDesignTimeDbContextFactory<GestionTiendasContext>
{
    public GestionTiendasContext CreateDbContext(string[] args)
    {
        var conexion = Environment.GetEnvironmentVariable("ConnectionStrings__GestionTiendas")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=GestionTiendas;Trusted_Connection=True;TrustServerCertificate=True";

        return new GestionTiendasContext(
            new DbContextOptionsBuilder<GestionTiendasContext>().UseSqlServer(conexion).Options);
    }
}
