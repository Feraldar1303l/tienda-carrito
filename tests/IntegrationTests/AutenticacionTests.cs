using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GestionTiendas.Front.Dtos;

namespace GestionTiendas.IntegrationTests;

[Collection("Api")]
public class AutenticacionTests(ApiFixture api)
{
    [Fact]
    public async Task Login_correcto_devuelve_un_token_que_identifica_al_cliente()
    {
        var http = await api.SesionAsync("cliente@example.com", "Cliente123*");

        var perfil = await http.GetFromJsonAsync<PerfilDto>("/api/auth/perfil");

        Assert.Equal(new PerfilDto(2, "Diego Rivas Montes", "cliente@example.com", "Cliente"), perfil);
    }

    [Theory]
    [InlineData("cliente@example.com", "incorrecta")]
    [InlineData("nadie@example.com", "Cliente123*")]
    [InlineData("marcos@example.com", "Cliente123*")]
    public async Task Login_incorrecto_responde_401(string correo, string contrasena)
    {
        var respuesta = await api.CreateClient().PostAsJsonAsync("/api/auth/login", new { correo, contrasena });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Theory]
    [InlineData("/api/auth/perfil")]
    [InlineData("/api/panel")]
    [InlineData("/api/clientes")]
    [InlineData("/api/tiendas")]
    [InlineData("/api/articulos")]
    [InlineData("/api/inventario")]
    [InlineData("/api/catalogo")]
    [InlineData("/api/carrito")]
    [InlineData("/api/compras")]
    public async Task Sin_token_responde_401(string ruta) =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.CreateClient().GetAsync(ruta)).StatusCode);

    [Fact]
    public async Task Un_token_alterado_responde_401()
    {
        var http = await api.SesionAsync("cliente@example.com", "Cliente123*");
        var partes = http.DefaultRequestHeaders.Authorization!.Parameter!.Split('.');
        partes[2] = new string(partes[2].Reverse().ToArray());
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", string.Join('.', partes));

        Assert.Equal(HttpStatusCode.Unauthorized, (await http.GetAsync("/api/carrito")).StatusCode);
    }

    [Theory]
    [InlineData("/api/panel")]
    [InlineData("/api/clientes")]
    [InlineData("/api/tiendas")]
    [InlineData("/api/articulos")]
    [InlineData("/api/inventario")]
    public async Task Un_cliente_no_entra_a_la_administracion(string ruta)
    {
        var http = await api.SesionAsync("cliente@example.com", "Cliente123*");

        Assert.Equal(HttpStatusCode.Forbidden, (await http.GetAsync(ruta)).StatusCode);
    }

    [Fact]
    public async Task Health_y_swagger_son_publicos()
    {
        var http = api.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/health")).StatusCode);
        Assert.Contains("/api/carrito/confirmar", await http.GetStringAsync("/swagger/v1/swagger.json"));
    }
}
