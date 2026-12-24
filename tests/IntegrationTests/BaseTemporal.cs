using Microsoft.Data.SqlClient;

namespace GestionTiendas.IntegrationTests;

internal static class BaseTemporal
{
    private static readonly string Servidor =
        Environment.GetEnvironmentVariable("TEST_SQLSERVER")
        ?? @"Server=(localdb)\MSSQLLocalDB;Trusted_Connection=True";

    public static string NuevoNombre() => $"GestionTiendas_Test_{Guid.NewGuid():N}";

    public static string CadenaConexion(string baseDatos) => new SqlConnectionStringBuilder(Servidor)
    {
        InitialCatalog = baseDatos,
        TrustServerCertificate = true,
        ConnectTimeout = 60
    }.ConnectionString;
}
