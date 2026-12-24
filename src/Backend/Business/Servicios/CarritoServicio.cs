using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;

namespace GestionTiendas.Business.Servicios;

public class CarritoServicio(
    ICarritoRepositorio carritos,
    IInventarioServicio inventario,
    IUnidadTrabajo unidadTrabajo,
    TimeProvider reloj) : ICarritoServicio
{
    public async Task<Carrito> ObtenerAsync(int idCliente, CancellationToken ct = default) =>
        await carritos.ObtenerPorClienteAsync(idCliente, ct) ?? new Carrito { IdCliente = idCliente };

    public async Task<Carrito> AgregarAsync(
        int idCliente, int idTienda, int idArticulo, int cantidad, CancellationToken ct = default)
    {
        if (cantidad <= 0)
            throw new ValidacionException("cantidad", "La cantidad debe ser mayor a cero.");

        var existencia = await inventario.ObtenerAsync(idTienda, idArticulo, ct);

        var carrito = await carritos.ObtenerPorClienteAsync(idCliente, ct);
        if (carrito is null)
        {
            carrito = new Carrito { IdCliente = idCliente };
            carritos.Agregar(carrito);
        }

        var detalle = carrito.Detalles.FirstOrDefault(d => d.IdTienda == idTienda && d.IdArticulo == idArticulo);

        var cantidadFinal = (long)(detalle?.Cantidad ?? 0) + cantidad;
        ReglasInventario.ValidarDisponibilidad(existencia, (int)Math.Min(cantidadFinal, int.MaxValue));

        if (detalle is null)
        {
            carrito.Detalles.Add(new CarritoDetalle
            {
                IdTienda = idTienda,
                IdArticulo = idArticulo,
                Inventario = existencia,
                Cantidad = cantidad
            });
        }
        else
        {
            detalle.Cantidad = (int)cantidadFinal;
        }

        return await GuardarAsync(carrito, ct);
    }

    public async Task<Carrito> CambiarCantidadAsync(int idCliente, int idDetalle, int cantidad, CancellationToken ct = default)
    {
        var (carrito, detalle) = await BuscarDetalleAsync(idCliente, idDetalle, ct);
        ReglasInventario.ValidarDisponibilidad(detalle.Inventario, cantidad);
        detalle.Cantidad = cantidad;
        return await GuardarAsync(carrito, ct);
    }

    public async Task<Carrito> QuitarAsync(int idCliente, int idDetalle, CancellationToken ct = default)
    {
        var (carrito, detalle) = await BuscarDetalleAsync(idCliente, idDetalle, ct);
        carrito.Detalles.Remove(detalle);
        return await GuardarAsync(carrito, ct);
    }

    public async Task VaciarAsync(int idCliente, CancellationToken ct = default)
    {
        var carrito = await carritos.ObtenerPorClienteAsync(idCliente, ct);
        if (carrito is null || carrito.Detalles.Count == 0)
            return;

        carrito.Detalles.Clear();
        await GuardarAsync(carrito, ct);
    }

    private async Task<(Carrito, CarritoDetalle)> BuscarDetalleAsync(int idCliente, int idDetalle, CancellationToken ct)
    {
        var carrito = await carritos.ObtenerPorClienteAsync(idCliente, ct);
        var detalle = carrito?.Detalles.FirstOrDefault(d => d.IdCarritoDetalle == idDetalle);

        return detalle is null
            ? throw new NoEncontradoException("El artículo ya no está en tu carrito.")
            : (carrito!, detalle);
    }

    private async Task<Carrito> GuardarAsync(Carrito carrito, CancellationToken ct)
    {
        carrito.FechaActualizacion = reloj.GetUtcNow().UtcDateTime;
        await unidadTrabajo.GuardarAsync(ct);
        return carrito;
    }
}
