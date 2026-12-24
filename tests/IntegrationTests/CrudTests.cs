using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GestionTiendas.IntegrationTests;

[Collection("Api")]
public class CrudTests(ApiFixture api)
{
    [Fact]
    public async Task Tiendas_ciclo_completo()
    {
        var sucursal = ApiFixture.Unico("Sucursal");
        await CicloAsync("/api/tiendas", "idTienda",
            new { sucursal, direccion = "Calle 1" },
            new { sucursal, direccion = "Calle 2", activo = true },
            "direccion", "Calle 2");
    }

    [Fact]
    public async Task Articulos_ciclo_completo()
    {
        var codigo = ApiFixture.Unico("CRUD");
        await CicloAsync("/api/articulos", "idArticulo",
            new { codigo, descripcion = "Original", precio = 10.5, imagenUrl = "https://example.com/a.png" },
            new { codigo, descripcion = "Editado", precio = 12, activo = true },
            "descripcion", "Editado");
    }

    [Fact]
    public async Task Clientes_ciclo_completo()
    {
        var correo = $"{ApiFixture.Unico("crud")}@example.com";
        await CicloAsync("/api/clientes", "idCliente",
            new { nombre = "Ana", apellidos = "Ruiz", direccion = "Calle 1", correo, contrasena = "Prueba123*" },
            new { nombre = "Ana María", apellidos = "Ruiz", direccion = "Calle 1", correo, activo = true },
            "nombre", "Ana María");
    }

    [Fact]
    public async Task La_respuesta_de_clientes_no_expone_la_contrasena()
    {
        var admin = await api.AdminAsync();

        var json = await admin.GetStringAsync("/api/clientes");

        Assert.DoesNotContain("contrasena", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Duplicados_responden_409()
    {
        var admin = await api.AdminAsync();

        var correo = await admin.PostAsJsonAsync("/api/clientes", new
        {
            nombre = "X", apellidos = "Y", direccion = "Z", correo = "CLIENTE@example.com", contrasena = "Prueba123*"
        });
        var codigo = await admin.PostAsJsonAsync("/api/articulos", new { codigo = "taz-001", descripcion = "X", precio = 1 });
        var sucursal = await admin.PostAsJsonAsync("/api/tiendas", new { sucursal = "Centro", direccion = "X" });

        Assert.All([correo, codigo, sucursal], r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));
    }

    [Theory]
    [InlineData("/api/articulos", """{"codigo":"X1","descripcion":"X","precio":0}""", "Precio")]
    [InlineData("/api/articulos", """{"codigo":"X1","descripcion":"","precio":5}""", "Descripcion")]
    [InlineData("/api/articulos", """{"codigo":"X1","descripcion":"X","precio":5,"imagenUrl":"javascript:alert(1)"}""", "ImagenUrl")]
    [InlineData("/api/clientes", """{"nombre":"A","apellidos":"B","direccion":"C","correo":"no-es-correo","contrasena":"Prueba123*"}""", "Correo")]
    [InlineData("/api/clientes", """{"nombre":"A","apellidos":"B","direccion":"C","correo":"corta@example.com","contrasena":"123"}""", "contrasena")]
    [InlineData("/api/inventario", """{"idTienda":1,"idArticulo":6,"stock":-1}""", "Stock")]
    public async Task Datos_no_validos_responden_400_con_el_campo(string ruta, string json, string campo)
    {
        var admin = await api.AdminAsync();

        var respuesta = await admin.PostAsync(ruta, new StringContent(json, System.Text.Encoding.UTF8, "application/json"));
        var problema = await respuesta.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.True(problema.GetProperty("errors").TryGetProperty(campo, out _), problema.ToString());
    }

    [Fact]
    public async Task Inventario_se_asigna_ajusta_y_quita()
    {
        var admin = await api.AdminAsync();
        var id = await api.ArticuloConStockAsync(stock: 4);
        var ruta = $"/api/inventario/1/{id}";

        var desactualizado = await admin.PutAsJsonAsync(ruta, new { stockAnterior = 9, stockNuevo = 20 });
        var conExistencia = await admin.DeleteAsync(ruta);
        var ajuste = await admin.PutAsJsonAsync(ruta, new { stockAnterior = 4, stockNuevo = 0 });
        var baja = await admin.DeleteAsync(ruta);

        Assert.Equal(HttpStatusCode.Conflict, desactualizado.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, conExistencia.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, ajuste.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, baja.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync(ruta)).StatusCode);
    }

    [Fact]
    public async Task El_stock_del_articulo_es_la_suma_de_las_sucursales()
    {
        var admin = await api.AdminAsync();
        var id = await api.ArticuloConStockAsync(stock: 4);
        (await admin.PostAsJsonAsync("/api/inventario", new { idTienda = 2, idArticulo = id, stock = 6 })).EnsureSuccessStatusCode();

        var articulo = await admin.GetFromJsonAsync<JsonElement>($"/api/articulos/{id}");

        Assert.Equal(10, articulo.GetProperty("stock").GetInt32());
    }

    private async Task CicloAsync(string ruta, string campoId, object alta, object cambios, string campo, string esperado)
    {
        var admin = await api.AdminAsync();

        var creado = await admin.PostAsJsonAsync(ruta, alta);
        Assert.Equal(HttpStatusCode.Created, creado.StatusCode);
        var id = (await creado.Content.ReadFromJsonAsync<JsonElement>()).GetProperty(campoId).GetInt32();
        Assert.EndsWith($"{ruta}/{id}", creado.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);

        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync($"{ruta}/{id}", cambios)).StatusCode);
        var editado = await admin.GetFromJsonAsync<JsonElement>($"{ruta}/{id}");
        Assert.Equal(esperado, editado.GetProperty(campo).GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"{ruta}/{id}")).StatusCode);
        var desactivado = await admin.GetFromJsonAsync<JsonElement>($"{ruta}/{id}");
        Assert.False(desactivado.GetProperty("activo").GetBoolean());

        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"{ruta}/999999")).StatusCode);
    }
}
