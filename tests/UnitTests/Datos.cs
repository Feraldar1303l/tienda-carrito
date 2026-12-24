using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using NSubstitute;

namespace GestionTiendas.UnitTests;

internal static class Datos
{
    public static TiendaArticulo Existencia(
        int stock, decimal precio = 100m, int idTienda = 1, int idArticulo = 1,
        bool articuloActivo = true, bool tiendaActiva = true) => new()
    {
        IdTienda = idTienda,
        IdArticulo = idArticulo,
        Stock = stock,
        Tienda = new Tienda { IdTienda = idTienda, Sucursal = $"Sucursal {idTienda}", Activo = tiendaActiva },
        Articulo = new Articulo
        {
            IdArticulo = idArticulo,
            Codigo = $"ART-{idArticulo}",
            Descripcion = $"Artículo {idArticulo}",
            Precio = precio,
            Activo = articuloActivo
        }
    };

    public static CarritoDetalle Renglon(TiendaArticulo existencia, int cantidad, int id = 1) => new()
    {
        IdCarritoDetalle = id,
        IdTienda = existencia.IdTienda,
        IdArticulo = existencia.IdArticulo,
        Inventario = existencia,
        Cantidad = cantidad
    };

    public static Carrito CarritoCon(params CarritoDetalle[] detalles) =>
        new() { IdCarrito = 1, IdCliente = 7, Detalles = detalles.ToList() };

    public static IUnidadTrabajo UnidadTrabajo()
    {
        var unidad = Substitute.For<IUnidadTrabajo>();
        unidad.EjecutarEnTransaccionAsync(Arg.Any<Func<Task>>(), Arg.Any<CancellationToken>())
            .Returns(llamada => llamada.Arg<Func<Task>>()());
        return unidad;
    }
}
