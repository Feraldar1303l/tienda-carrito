using System.Net;
using System.Net.Http.Json;
using GestionTiendas.Front.Dtos;

namespace GestionTiendas.IntegrationTests;

[Collection("Api")]
public class CompraTests(ApiFixture api)
{
    [Fact]
    public async Task Flujo_completo_agregar_confirmar_descontar_y_consultar_historial()
    {
        var cliente = await api.ClienteNuevoAsync();
        var idArticulo = await api.ArticuloConStockAsync(stock: 10, precio: 49.90m);

        await AgregarAsync(cliente, idArticulo, 2);
        var carrito = await LeerAsync<CarritoDto>(await AgregarAsync(cliente, idArticulo, 1));
        Assert.Equal((3, 149.70m), (carrito.Piezas, carrito.Total));
        Assert.Equal(10, await api.StockAsync(idArticulo));

        var respuesta = await ConfirmarAsync(cliente, carrito.Total);
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var compra = await LeerAsync<CompraDto>(respuesta);

        Assert.Equal(7, await api.StockAsync(idArticulo));
        Assert.Empty((await cliente.GetFromJsonAsync<CarritoDto>("/api/carrito"))!.Detalles);

        var historial = await cliente.GetFromJsonAsync<List<CompraDto>>("/api/compras");
        var registrada = Assert.Single(historial!);
        Assert.Equal((compra.IdCompra, 149.70m, 3), (registrada.IdCompra, registrada.Total, registrada.Piezas));
        Assert.Equal(DateTimeKind.Utc, registrada.FechaCompra.Kind);
    }

    [Fact]
    public async Task El_historial_no_cambia_al_editar_el_articulo()
    {
        var admin = await api.AdminAsync();
        var cliente = await api.ClienteNuevoAsync();
        var id = await api.ArticuloConStockAsync(stock: 5, precio: 80m);
        await AgregarAsync(cliente, id, 1);
        await ConfirmarAsync(cliente, 80m);

        (await admin.PutAsJsonAsync($"/api/articulos/{id}", new
        {
            codigo = ApiFixture.Unico("NUEVO"), descripcion = "Renombrado", precio = 500, activo = false
        })).EnsureSuccessStatusCode();

        var detalle = (await cliente.GetFromJsonAsync<List<CompraDto>>("/api/compras"))!.Single().Detalles.Single();
        Assert.Equal(("Artículo de prueba", 80m), (detalle.Descripcion, detalle.PrecioUnitario));
    }

    [Fact]
    public async Task No_se_puede_agregar_mas_que_el_stock_ni_un_articulo_agotado()
    {
        var cliente = await api.ClienteNuevoAsync();
        var escaso = await api.ArticuloConStockAsync(stock: 2);
        var agotado = await api.ArticuloConStockAsync(stock: 0);

        Assert.Equal(HttpStatusCode.Conflict, (await AgregarAsync(cliente, escaso, 3)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await AgregarAsync(cliente, agotado, 1)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await AgregarAsync(cliente, escaso, 0)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await AgregarAsync(cliente, 999999, 1)).StatusCode);
    }

    [Fact]
    public async Task Modificar_y_quitar_renglones()
    {
        var cliente = await api.ClienteNuevoAsync();
        var otro = await api.ClienteNuevoAsync();
        var id = await api.ArticuloConStockAsync(stock: 5, precio: 10m);
        var renglon = (await LeerAsync<CarritoDto>(await AgregarAsync(cliente, id, 1))).Detalles.Single();
        var ruta = $"/api/carrito/detalles/{renglon.IdDetalle}";

        var editado = await LeerAsync<CarritoDto>(await cliente.PutAsJsonAsync(ruta, new { cantidad = 5 }));
        Assert.Equal(50m, editado.Total);
        Assert.Equal(HttpStatusCode.Conflict, (await cliente.PutAsJsonAsync(ruta, new { cantidad = 6 })).StatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await otro.DeleteAsync(ruta)).StatusCode);

        Assert.Empty((await LeerAsync<CarritoDto>(await cliente.DeleteAsync(ruta))).Detalles);
    }

    [Fact]
    public async Task Confirmar_revalida_stock_precio_y_carrito_vacio()
    {
        var admin = await api.AdminAsync();
        var cliente = await api.ClienteNuevoAsync();
        Assert.Equal(HttpStatusCode.Conflict, (await ConfirmarAsync(cliente, 0)).StatusCode);

        var id = await api.ArticuloConStockAsync(stock: 5, precio: 10m);
        await AgregarAsync(cliente, id, 4);
        Assert.Equal(HttpStatusCode.Conflict, (await ConfirmarAsync(cliente, 39m)).StatusCode);

        await admin.PutAsJsonAsync($"/api/inventario/1/{id}", new { stockAnterior = 5, stockNuevo = 3 });
        var carrito = await cliente.GetFromJsonAsync<CarritoDto>("/api/carrito");
        Assert.False(carrito!.Detalles.Single().Disponible);
        Assert.Equal(HttpStatusCode.Conflict, (await ConfirmarAsync(cliente, 40m)).StatusCode);
        Assert.Equal(3, await api.StockAsync(id));
    }

    [Fact]
    public async Task Una_compra_ajena_responde_404()
    {
        var cliente = await api.ClienteNuevoAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync("/api/compras/1")).StatusCode);
    }

    [Fact]
    public async Task Compras_simultaneas_no_venden_mas_que_el_stock_y_las_fallidas_se_revierten()
    {
        const int compradores = 8, ultimasPiezas = 3;
        var abundante = await api.ArticuloConStockAsync(stock: 100, precio: 10m);
        var escaso = await api.ArticuloConStockAsync(stock: ultimasPiezas, precio: 20m);

        var clientes = new List<HttpClient>();
        for (var i = 0; i < compradores; i++)
        {
            var cliente = await api.ClienteNuevoAsync();
            await AgregarAsync(cliente, abundante, 1);
            await AgregarAsync(cliente, escaso, 1);
            clientes.Add(cliente);
        }

        var respuestas = await Task.WhenAll(clientes.Select(c => ConfirmarAsync(c, 30m)));

        Assert.Equal(ultimasPiezas, respuestas.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(compradores - ultimasPiezas, respuestas.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(0, await api.StockAsync(escaso));
        Assert.Equal(100 - ultimasPiezas, await api.StockAsync(abundante));
    }

    [Fact]
    public async Task Confirmar_varias_veces_a_la_vez_registra_una_sola_compra()
    {
        var cliente = await api.ClienteNuevoAsync();
        var id = await api.ArticuloConStockAsync(stock: 50, precio: 10m);
        await AgregarAsync(cliente, id, 2);

        var respuestas = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => ConfirmarAsync(cliente, 20m)));

        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, respuestas.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(48, await api.StockAsync(id));
        Assert.Single((await cliente.GetFromJsonAsync<List<CompraDto>>("/api/compras"))!);
    }

    private static Task<HttpResponseMessage> AgregarAsync(HttpClient http, int idArticulo, int cantidad) =>
        http.PostAsJsonAsync("/api/carrito/detalles", new { idTienda = 1, idArticulo, cantidad });

    private static Task<HttpResponseMessage> ConfirmarAsync(HttpClient http, decimal totalEsperado) =>
        http.PostAsJsonAsync("/api/carrito/confirmar", new { totalEsperado });

    private static async Task<T> LeerAsync<T>(HttpResponseMessage respuesta)
    {
        respuesta.EnsureSuccessStatusCode();
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }
}
