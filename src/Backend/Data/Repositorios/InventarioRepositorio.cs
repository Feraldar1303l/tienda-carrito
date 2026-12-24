using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class InventarioRepositorio(GestionTiendasContext contexto) : IInventarioRepositorio
{
    public Task<List<TiendaArticulo>> ListarAsync(int? idTienda, int? idArticulo, CancellationToken ct = default) =>
        contexto.TiendaArticulo.AsNoTracking()
            .Include(i => i.Tienda)
            .Include(i => i.Articulo)
            .Where(i => (idTienda == null || i.IdTienda == idTienda) && (idArticulo == null || i.IdArticulo == idArticulo))
            .OrderBy(i => i.Tienda.Sucursal).ThenBy(i => i.Articulo.Descripcion)
            .ToListAsync(ct);

    public Task<TiendaArticulo?> ObtenerAsync(int idTienda, int idArticulo, CancellationToken ct = default) =>
        contexto.TiendaArticulo
            .Include(i => i.Tienda)
            .Include(i => i.Articulo)
            .FirstOrDefaultAsync(i => i.IdTienda == idTienda && i.IdArticulo == idArticulo, ct);

    public void Agregar(TiendaArticulo inventario) => contexto.TiendaArticulo.Add(inventario);

    public void Eliminar(TiendaArticulo inventario) => contexto.TiendaArticulo.Remove(inventario);

    public async Task<bool> DescontarAsync(int idTienda, int idArticulo, int cantidad, CancellationToken ct = default) =>
        await contexto.TiendaArticulo
            .Where(i => i.IdTienda == idTienda && i.IdArticulo == idArticulo && i.Stock >= cantidad)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.Stock, i => i.Stock - cantidad), ct) == 1;

    public async Task<bool> AjustarAsync(
        int idTienda, int idArticulo, int stockAnterior, int stockNuevo, CancellationToken ct = default) =>
        await contexto.TiendaArticulo
            .Where(i => i.IdTienda == idTienda && i.IdArticulo == idArticulo && i.Stock == stockAnterior)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.Stock, stockNuevo), ct) == 1;
}
