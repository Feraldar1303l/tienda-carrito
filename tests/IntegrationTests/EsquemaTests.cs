using System.Text.RegularExpressions;
using GestionTiendas.Data;
using GestionTiendas.Data.Inicializacion;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace GestionTiendas.IntegrationTests;

public sealed partial class EsquemaTests : IAsyncLifetime
{
    private readonly string _porMigraciones = BaseTemporal.NuevoNombre();
    private readonly string _porScripts = BaseTemporal.NuevoNombre();

    public async Task InitializeAsync()
    {
        await InicializarAsync(_porMigraciones);
        await EjecutarScriptsAsync();
    }

    public async Task DisposeAsync()
    {
        await using var a = Contexto(_porMigraciones);
        await using var b = Contexto(_porScripts);
        await a.Database.EnsureDeletedAsync();
        await b.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task Migraciones_y_scripts_generan_el_mismo_esquema()
    {
        var migraciones = await ConsultarAsync(_porMigraciones, ConsultaEsquema);
        var scripts = await ConsultarAsync(_porScripts, ConsultaEsquema);

        Assert.True(migraciones.Count > 80, "La consulta del esquema devolvió menos elementos de los esperados.");
        Assert.Equal(migraciones, scripts);
    }

    [Fact]
    public async Task Ambas_modalidades_parten_de_los_mismos_datos()
    {
        var migraciones = await ConsultarAsync(_porMigraciones, ConsultaDatos);

        Assert.Equal(migraciones, await ConsultarAsync(_porScripts, ConsultaDatos));
        Assert.Contains("Totales que no cuadran: 0", migraciones);
    }

    [Fact]
    public async Task Repetir_scripts_o_arrancar_la_api_sobre_ellos_no_cambia_nada()
    {
        var antes = await ConsultarAsync(_porScripts, ConsultaDatos);

        await EjecutarScriptsAsync();
        await InicializarAsync(_porScripts);

        Assert.Equal(antes, await ConsultarAsync(_porScripts, ConsultaDatos));
    }

    [Fact]
    public async Task El_modelo_no_tiene_cambios_sin_migracion()
    {
        await using var contexto = Contexto(_porMigraciones);
        Assert.Empty(await contexto.Database.GetPendingMigrationsAsync());

        var instantanea = contexto.GetService<Microsoft.EntityFrameworkCore.Migrations.IMigrationsAssembly>().ModelSnapshot!.Model;
        var inicializado = contexto.GetService<Microsoft.EntityFrameworkCore.Infrastructure.IModelRuntimeInitializer>().Initialize(instantanea);
        var diferencias = contexto.GetService<Microsoft.EntityFrameworkCore.Migrations.IMigrationsModelDiffer>().GetDifferences(
            inicializado.GetRelationalModel(),
            contexto.GetService<Microsoft.EntityFrameworkCore.Metadata.IDesignTimeModel>().Model.GetRelationalModel());

        Assert.Empty(diferencias);
    }

    private static GestionTiendasContext Contexto(string baseDatos) => new(
        new DbContextOptionsBuilder<GestionTiendasContext>().UseSqlServer(BaseTemporal.CadenaConexion(baseDatos)).Options);

    private static async Task InicializarAsync(string baseDatos)
    {
        await using var contexto = Contexto(baseDatos);
        await new InicializadorBaseDatos(contexto, NullLogger<InicializadorBaseDatos>.Instance).EjecutarAsync();
    }

    private async Task EjecutarScriptsAsync()
    {
        await using var conexion = new SqlConnection(BaseTemporal.CadenaConexion("master"));
        await conexion.OpenAsync();

        var archivos = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "sql-server"), "0*.sql").Order().ToList();
        Assert.Equal(5, archivos.Count);

        foreach (var archivo in archivos)
        {
            var script = NombreBase().Replace(await File.ReadAllTextAsync(archivo), _porScripts);
            foreach (var lote in SeparadorGo().Split(script).Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                await using var comando = new SqlCommand(lote, conexion);
                await comando.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<string>> ConsultarAsync(string baseDatos, string sql)
    {
        await using var conexion = new SqlConnection(BaseTemporal.CadenaConexion(baseDatos));
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        var filas = new List<string>();
        while (await lector.ReadAsync())
            filas.Add(lector.GetString(0));
        return filas;
    }

    private const string ConsultaEsquema = """
        SELECT x.elemento COLLATE DATABASE_DEFAULT FROM (
            SELECT CONCAT('columna ', t.name, '.', c.name, ' ', ty.name, '(', c.max_length, ',', c.precision, ',', c.scale,
                          ') null=', c.is_nullable, ' identity=', c.is_identity, ' default=', d.definition) AS elemento
            FROM sys.tables t
            JOIN sys.columns c ON c.object_id = t.object_id
            JOIN sys.types ty ON ty.user_type_id = c.user_type_id
            LEFT JOIN sys.default_constraints d ON d.object_id = c.default_object_id
            UNION ALL
            SELECT CONCAT('check ', OBJECT_NAME(parent_object_id), '.', name, ' ', definition, ' confiable=', 1 - is_not_trusted)
            FROM sys.check_constraints
            UNION ALL
            SELECT CONCAT('indice ', OBJECT_NAME(i.object_id), '.', i.name, ' ', i.type_desc, ' unico=', i.is_unique, ' pk=', i.is_primary_key, ' (',
                          (SELECT STRING_AGG(CONCAT(c.name, IIF(ic.is_descending_key = 1, ' desc', ''), IIF(ic.is_included_column = 1, ' incl', '')), ',')
                                  WITHIN GROUP (ORDER BY ic.key_ordinal, ic.index_column_id)
                           FROM sys.index_columns ic
                           JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                           WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id), ')')
            FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id
            WHERE i.name IS NOT NULL
            UNION ALL
            SELECT CONCAT('fk ', fk.name, ' ', OBJECT_NAME(fk.parent_object_id), ' -> ', OBJECT_NAME(fk.referenced_object_id), ' ', fk.delete_referential_action_desc, ' (',
                          (SELECT STRING_AGG(CONCAT(COL_NAME(k.parent_object_id, k.parent_column_id), '=', COL_NAME(k.referenced_object_id, k.referenced_column_id)), ',')
                                  WITHIN GROUP (ORDER BY k.constraint_column_id)
                           FROM sys.foreign_key_columns k WHERE k.constraint_object_id = fk.object_id), ')')
            FROM sys.foreign_keys fk
            UNION ALL
            SELECT CONCAT('migracion ', MigrationId, ' ', ProductVersion) FROM dbo.__EFMigrationsHistory
        ) x ORDER BY 1
        """;

    private const string ConsultaDatos = """
        SELECT CONCAT('Clientes ', IdCliente, Nombre, Apellidos, Correo, ContrasenaHash, Rol, Activo) COLLATE DATABASE_DEFAULT FROM dbo.Clientes
        UNION ALL SELECT CONCAT('Tiendas ', IdTienda, Sucursal, Direccion, Activo) FROM dbo.Tiendas
        UNION ALL SELECT CONCAT('Articulos ', IdArticulo, Codigo, Descripcion, Precio, ImagenUrl) FROM dbo.Articulos
        UNION ALL SELECT CONCAT('Inventario ', IdTienda, '-', IdArticulo, '-', Stock) FROM dbo.TiendaArticulo
        UNION ALL SELECT CONCAT('Compras ', IdCompra, '-', IdCliente, '-', Total) FROM dbo.Compras
        UNION ALL SELECT CONCAT('Detalles ', IdCompra, '-', IdTienda, '-', IdArticulo, '-', Cantidad, '-', PrecioUnitario) FROM dbo.CompraDetalles
        UNION ALL SELECT CONCAT('Totales que no cuadran: ', COUNT(*)) FROM dbo.Compras c
                  WHERE c.Total <> (SELECT SUM(d.Cantidad * d.PrecioUnitario) FROM dbo.CompraDetalles d WHERE d.IdCompra = c.IdCompra)
        ORDER BY 1
        """;

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline)]
    private static partial Regex SeparadorGo();

    [GeneratedRegex(@"(?<=\[|N')GestionTiendas(?=\]|')")]
    private static partial Regex NombreBase();
}
