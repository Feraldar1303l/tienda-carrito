using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;

namespace GestionTiendas.Business.Servicios;

public class CompraServicio(
    ICompraRepositorio compras,
    ICarritoRepositorio carritos,
    IInventarioRepositorio inventario,
    IClienteRepositorio clientes,
    IUnidadTrabajo unidadTrabajo,
    TimeProvider reloj) : ICompraServicio
{
    public async Task<Compra> ConfirmarAsync(int idCliente, decimal totalEsperado, CancellationToken ct = default)
    {
        var cliente = await clientes.ObtenerAsync(idCliente, ct);
        if (cliente is null || !cliente.Activo)
            throw new ConflictoException("Tu cuenta no está activa.");

        var carrito = await carritos.ObtenerPorClienteAsync(idCliente, ct);
        if (carrito is null || carrito.Detalles.Count == 0)
            throw new ConflictoException("Tu carrito está vacío.");

        foreach (var detalle in carrito.Detalles)
            ReglasInventario.ValidarDisponibilidad(detalle.Inventario, detalle.Cantidad);

        if (carrito.Total != totalEsperado)
            throw new ConflictoException("Los precios o cantidades cambiaron. Revisa el nuevo total antes de confirmar.");

        var ahora = reloj.GetUtcNow().UtcDateTime;
        var compra = CrearCompra(carrito, ahora);

        await unidadTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            foreach (var detalle in compra.Detalles.OrderBy(d => d.IdTienda).ThenBy(d => d.IdArticulo))
            {
                if (!await inventario.DescontarAsync(detalle.IdTienda, detalle.IdArticulo, detalle.Cantidad, ct))
                    throw new ConflictoException(
                        $"\"{detalle.DescripcionArticulo}\" ya no tiene existencia suficiente en {detalle.NombreSucursal}.");
            }

            compras.Agregar(compra);
            carrito.Detalles.Clear();
            carrito.FechaActualizacion = ahora;
            await unidadTrabajo.GuardarAsync(ct);
        }, ct);

        return compra;
    }

    public Task<List<Compra>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default) =>
        compras.ListarPorClienteAsync(idCliente, ct);

    public async Task<Compra> ObtenerAsync(int idCliente, int idCompra, CancellationToken ct = default)
    {
        var compra = await compras.ObtenerAsync(idCompra, ct);
        return compra?.IdCliente == idCliente
            ? compra
            : throw new NoEncontradoException("La compra no existe.");
    }

    private static Compra CrearCompra(Carrito carrito, DateTime fecha)
    {
        var compra = new Compra
        {
            IdCliente = carrito.IdCliente,
            FechaCompra = fecha,
            Detalles = carrito.Detalles.Select(d => new CompraDetalle
            {
                IdTienda = d.IdTienda,
                IdArticulo = d.IdArticulo,
                CodigoArticulo = d.Inventario.Articulo.Codigo,
                DescripcionArticulo = d.Inventario.Articulo.Descripcion,
                NombreSucursal = d.Inventario.Tienda.Sucursal,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.Inventario.Articulo.Precio
            }).ToList()
        };

        compra.Total = compra.Detalles.Sum(d => d.Subtotal);
        return compra;
    }
}
