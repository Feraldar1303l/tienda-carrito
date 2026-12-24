using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Business.Servicios;
using GestionTiendas.Entities;
using NSubstitute;

namespace GestionTiendas.UnitTests;

public class CompraServicioTests
{
    private const int IdCliente = 7;

    private readonly ICompraRepositorio _compras = Substitute.For<ICompraRepositorio>();
    private readonly ICarritoRepositorio _carritos = Substitute.For<ICarritoRepositorio>();
    private readonly IInventarioRepositorio _inventario = Substitute.For<IInventarioRepositorio>();
    private readonly IClienteRepositorio _clientes = Substitute.For<IClienteRepositorio>();
    private readonly IUnidadTrabajo _unidad = Datos.UnidadTrabajo();
    private readonly CompraServicio _servicio;

    public CompraServicioTests()
    {
        _clientes.ObtenerAsync(IdCliente).Returns(new Cliente { IdCliente = IdCliente });
        _inventario.DescontarAsync(default, default, default).ReturnsForAnyArgs(true);
        _servicio = new CompraServicio(_compras, _carritos, _inventario, _clientes, _unidad, TimeProvider.System);
    }

    [Fact]
    public async Task Confirmar_registra_la_compra_descuenta_y_vacia_el_carrito()
    {
        var carrito = ConCarrito(
            Datos.Renglon(Datos.Existencia(stock: 5, precio: 129m, idTienda: 1, idArticulo: 1), 2),
            Datos.Renglon(Datos.Existencia(stock: 9, precio: 185.50m, idTienda: 2, idArticulo: 3), 1));

        var compra = await _servicio.ConfirmarAsync(IdCliente, 443.50m);

        Assert.Equal(443.50m, compra.Total);
        Assert.Equal(IdCliente, compra.IdCliente);
        Assert.Equal([258m, 185.50m], compra.Detalles.Select(d => d.Subtotal));
        await _inventario.Received(1).DescontarAsync(1, 1, 2);
        await _inventario.Received(1).DescontarAsync(2, 3, 1);
        _compras.Received(1).Agregar(compra);
        Assert.Empty(carrito.Detalles);
    }

    [Fact]
    public async Task El_detalle_conserva_los_datos_del_momento_de_la_compra()
    {
        var existencia = Datos.Existencia(stock: 5, precio: 100m);
        ConCarrito(Datos.Renglon(existencia, 1));

        var compra = await _servicio.ConfirmarAsync(IdCliente, 100m);
        existencia.Articulo.Precio = 999m;
        existencia.Articulo.Descripcion = "Otro nombre";
        existencia.Tienda.Sucursal = "Otra sucursal";

        var detalle = Assert.Single(compra.Detalles);
        Assert.Equal(100m, detalle.PrecioUnitario);
        Assert.Equal("Artículo 1", detalle.DescripcionArticulo);
        Assert.Equal("Sucursal 1", detalle.NombreSucursal);
    }

    [Fact]
    public async Task Si_otro_cliente_se_lleva_las_piezas_no_se_registra_la_compra()
    {
        var carrito = ConCarrito(Datos.Renglon(Datos.Existencia(stock: 1), 1));
        _inventario.DescontarAsync(1, 1, 1).Returns(false);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.ConfirmarAsync(IdCliente, 100m));

        _compras.DidNotReceiveWithAnyArgs().Agregar(default!);
        await _unidad.DidNotReceive().GuardarAsync();
        Assert.Single(carrito.Detalles);
    }

    [Fact]
    public async Task Rechaza_si_el_stock_bajo_desde_que_se_agrego_al_carrito()
    {
        ConCarrito(Datos.Renglon(Datos.Existencia(stock: 1), 2));

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.ConfirmarAsync(IdCliente, 200m));

        await _inventario.DidNotReceiveWithAnyArgs().DescontarAsync(default, default, default);
    }

    [Fact]
    public async Task Rechaza_si_el_total_ya_no_es_el_que_vio_el_cliente()
    {
        ConCarrito(Datos.Renglon(Datos.Existencia(stock: 5, precio: 120m), 1));

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.ConfirmarAsync(IdCliente, 100m));
    }

    [Fact]
    public async Task Rechaza_carrito_vacio()
    {
        ConCarrito();

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.ConfirmarAsync(IdCliente, 0m));
    }

    [Fact]
    public async Task Rechaza_a_un_cliente_desactivado_aunque_su_token_siga_vigente()
    {
        _clientes.ObtenerAsync(IdCliente).Returns(new Cliente { IdCliente = IdCliente, Activo = false });
        ConCarrito(Datos.Renglon(Datos.Existencia(stock: 5), 1));

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.ConfirmarAsync(IdCliente, 100m));
    }

    [Fact]
    public async Task Una_compra_ajena_se_reporta_como_inexistente()
    {
        _compras.ObtenerAsync(50).Returns(new Compra { IdCompra = 50, IdCliente = 99 });

        await Assert.ThrowsAsync<NoEncontradoException>(() => _servicio.ObtenerAsync(IdCliente, 50));
    }

    private Carrito ConCarrito(params CarritoDetalle[] detalles)
    {
        var carrito = Datos.CarritoCon(detalles);
        _carritos.ObtenerPorClienteAsync(IdCliente).Returns(carrito);
        return carrito;
    }
}
