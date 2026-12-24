using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;

namespace GestionTiendas.Business.Servicios;

public class InventarioServicio(
    IInventarioRepositorio inventario,
    ITiendaServicio tiendas,
    IArticuloServicio articulos,
    IUnidadTrabajo unidadTrabajo) : IInventarioServicio
{
    public Task<List<TiendaArticulo>> ListarAsync(int? idTienda, int? idArticulo, CancellationToken ct = default) =>
        inventario.ListarAsync(idTienda, idArticulo, ct);

    public async Task<TiendaArticulo> ObtenerAsync(int idTienda, int idArticulo, CancellationToken ct = default) =>
        await inventario.ObtenerAsync(idTienda, idArticulo, ct)
        ?? throw new NoEncontradoException("El artículo no está asignado a esa sucursal.");

    public async Task<TiendaArticulo> AsignarAsync(int idTienda, int idArticulo, int stock, CancellationToken ct = default)
    {
        Validar.StockNoNegativo(stock);

        var tienda = await tiendas.ObtenerAsync(idTienda, ct);
        var articulo = await articulos.ObtenerAsync(idArticulo, ct);

        if (!tienda.Activo || !articulo.Activo)
            throw new ConflictoException("Solo se pueden asignar artículos activos a sucursales activas.");

        if (await inventario.ObtenerAsync(idTienda, idArticulo, ct) is not null)
            throw new ConflictoException($"\"{articulo.Descripcion}\" ya está asignado a {tienda.Sucursal}.");

        var nuevo = new TiendaArticulo { Tienda = tienda, Articulo = articulo, Stock = stock };
        inventario.Agregar(nuevo);
        await unidadTrabajo.GuardarAsync(ct);
        return nuevo;
    }

    public async Task AjustarStockAsync(
        int idTienda, int idArticulo, int stockAnterior, int stockNuevo, CancellationToken ct = default)
    {
        Validar.StockNoNegativo(stockNuevo);
        await ObtenerAsync(idTienda, idArticulo, ct);

        if (!await inventario.AjustarAsync(idTienda, idArticulo, stockAnterior, stockNuevo, ct))
            throw new ConflictoException("La existencia cambió mientras la editabas. Revisa el valor actual e intenta de nuevo.");
    }

    public async Task QuitarAsync(int idTienda, int idArticulo, CancellationToken ct = default)
    {
        var registro = await ObtenerAsync(idTienda, idArticulo, ct);

        if (registro.Stock > 0)
            throw new ConflictoException("La sucursal todavía tiene existencias de este artículo. Ajusta el stock a cero antes de quitarlo.");

        inventario.Eliminar(registro);
        await unidadTrabajo.GuardarAsync(ct);
    }
}
