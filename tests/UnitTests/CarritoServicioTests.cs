using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Business.Servicios;
using GestionTiendas.Entities;
using NSubstitute;

namespace GestionTiendas.UnitTests;

public class CarritoServicioTests
{
    private const int IdCliente = 7;

    private readonly ICarritoRepositorio _carritos = Substitute.For<ICarritoRepositorio>();
    private readonly IInventarioServicio _inventario = Substitute.For<IInventarioServicio>();
    private readonly IUnidadTrabajo _unidad = Datos.UnidadTrabajo();
    private readonly CarritoServicio _servicio;

    public CarritoServicioTests() =>
        _servicio = new CarritoServicio(_carritos, _inventario, _unidad, TimeProvider.System);

    [Fact]
    public async Task Agregar_crea_el_carrito_la_primera_vez()
    {
        _inventario.ObtenerAsync(1, 1).Returns(Datos.Existencia(stock: 10, precio: 25.50m));

        var carrito = await _servicio.AgregarAsync(IdCliente, 1, 1, 3);

        _carritos.Received(1).Agregar(carrito);
        await _unidad.Received(1).GuardarAsync();
        Assert.Equal(IdCliente, carrito.IdCliente);
        Assert.Equal(76.50m, carrito.Total);
    }

    [Fact]
    public async Task Agregar_el_mismo_articulo_suma_la_cantidad()
    {
        var existencia = Datos.Existencia(stock: 10);
        ConCarrito(Datos.Renglon(existencia, 4));
        _inventario.ObtenerAsync(1, 1).Returns(existencia);

        var carrito = await _servicio.AgregarAsync(IdCliente, 1, 1, 6);

        Assert.Equal(10, Assert.Single(carrito.Detalles).Cantidad);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(int.MaxValue)]
    public async Task Agregar_considera_lo_que_ya_esta_en_el_carrito(int cantidad)
    {
        var existencia = Datos.Existencia(stock: 10);
        var original = ConCarrito(Datos.Renglon(existencia, 4));
        _inventario.ObtenerAsync(1, 1).Returns(existencia);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.AgregarAsync(IdCliente, 1, 1, cantidad));

        Assert.Equal(4, original.Detalles.Single().Cantidad);
        await _unidad.DidNotReceive().GuardarAsync();
    }

    [Fact]
    public async Task El_mismo_articulo_de_otra_sucursal_es_un_renglon_distinto()
    {
        ConCarrito(Datos.Renglon(Datos.Existencia(stock: 10, idTienda: 1), 2));
        _inventario.ObtenerAsync(2, 1).Returns(Datos.Existencia(stock: 3, idTienda: 2));

        var carrito = await _servicio.AgregarAsync(IdCliente, 2, 1, 3);

        Assert.Equal(2, carrito.Detalles.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Agregar_rechaza_cantidades_no_positivas(int cantidad) =>
        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.AgregarAsync(IdCliente, 1, 1, cantidad));

    [Fact]
    public async Task Cambiar_cantidad_recalcula_el_total()
    {
        ConCarrito(
            Datos.Renglon(Datos.Existencia(stock: 10, precio: 19.99m), 1, id: 1),
            Datos.Renglon(Datos.Existencia(stock: 10, precio: 5m, idArticulo: 2), 2, id: 2));

        var carrito = await _servicio.CambiarCantidadAsync(IdCliente, 1, 3);

        Assert.Equal(69.97m, carrito.Total);
    }

    [Fact]
    public async Task Cambiar_cantidad_rechaza_mas_que_el_stock()
    {
        ConCarrito(Datos.Renglon(Datos.Existencia(stock: 2), 1));

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.CambiarCantidadAsync(IdCliente, 1, 3));
    }

    [Fact]
    public async Task Un_renglon_que_no_es_del_carrito_no_se_encuentra()
    {
        ConCarrito(Datos.Renglon(Datos.Existencia(stock: 2), 1, id: 1));

        await Assert.ThrowsAsync<NoEncontradoException>(() => _servicio.QuitarAsync(IdCliente, 99));
    }

    private Carrito ConCarrito(params CarritoDetalle[] detalles)
    {
        var carrito = Datos.CarritoCon(detalles);
        _carritos.ObtenerPorClienteAsync(IdCliente).Returns(carrito);
        return carrito;
    }
}
