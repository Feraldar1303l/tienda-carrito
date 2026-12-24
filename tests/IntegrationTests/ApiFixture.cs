using System.Net.Http.Headers;
using System.Net.Http.Json;
using GestionTiendas.Data;
using GestionTiendas.Front.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GestionTiendas.IntegrationTests;

[CollectionDefinition("Api")]
public class ColeccionApi : ICollectionFixture<ApiFixture>;

public sealed class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static int _consecutivo;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:GestionTiendas", BaseTemporal.CadenaConexion(_base));
        builder.UseSetting("BaseDatos:InicializarAlArrancar", "true");
        builder.UseSetting("Swagger:Habilitado", "true");
        builder.UseSetting("Jwt:Clave", Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"));
    }

    private readonly string _base = BaseTemporal.NuevoNombre();

    public Task InitializeAsync()
    {
        _ = Server;
        return Task.CompletedTask;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        using (var alcance = Services.CreateScope())
            await alcance.ServiceProvider.GetRequiredService<GestionTiendasContext>().Database.EnsureDeletedAsync();
        await base.DisposeAsync();
    }

    public static string Unico(string prefijo) => $"{prefijo}-{Interlocked.Increment(ref _consecutivo)}";

    public Task<HttpClient> AdminAsync() => SesionAsync("admin@example.com", "Admin123*");

    public async Task<HttpClient> SesionAsync(string correo, string contrasena)
    {
        var http = CreateClient();
        var respuesta = await http.PostAsJsonAsync("/api/auth/login", new { correo, contrasena });
        respuesta.EnsureSuccessStatusCode();
        var login = await respuesta.Content.ReadFromJsonAsync<LoginResponse>();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return http;
    }

    public async Task<HttpClient> ClienteNuevoAsync()
    {
        var admin = await AdminAsync();
        var correo = $"{Unico("prueba")}@example.com";
        var alta = await admin.PostAsJsonAsync("/api/clientes", new
        {
            nombre = "Prueba", apellidos = "Integración", direccion = "Calle 1", correo, contrasena = "Prueba123*"
        });
        alta.EnsureSuccessStatusCode();
        return await SesionAsync(correo, "Prueba123*");
    }

    public async Task<int> ArticuloConStockAsync(int stock, decimal precio = 100m)
    {
        var admin = await AdminAsync();
        var alta = await admin.PostAsJsonAsync("/api/articulos", new
        {
            codigo = Unico("PRU"), descripcion = "Artículo de prueba", precio
        });
        alta.EnsureSuccessStatusCode();
        var articulo = await alta.Content.ReadFromJsonAsync<ArticuloDto>();
        (await admin.PostAsJsonAsync("/api/inventario", new { idTienda = 1, idArticulo = articulo!.IdArticulo, stock }))
            .EnsureSuccessStatusCode();
        return articulo.IdArticulo;
    }

    public async Task<int> StockAsync(int idArticulo)
    {
        using var alcance = Services.CreateScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<GestionTiendasContext>();
        return await contexto.TiendaArticulo
            .Where(i => i.IdTienda == 1 && i.IdArticulo == idArticulo).Select(i => i.Stock).SingleAsync();
    }
}
