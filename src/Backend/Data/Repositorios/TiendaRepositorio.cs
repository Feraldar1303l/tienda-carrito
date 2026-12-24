using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class TiendaRepositorio(GestionTiendasContext contexto) : ITiendaRepositorio
{
    public Task<List<Tienda>> ListarAsync(CancellationToken ct = default) =>
        contexto.Tiendas.AsNoTracking().OrderBy(t => t.Sucursal).ToListAsync(ct);

    public Task<Tienda?> ObtenerAsync(int idTienda, CancellationToken ct = default) =>
        contexto.Tiendas.FirstOrDefaultAsync(t => t.IdTienda == idTienda, ct);

    public Task<bool> ExisteSucursalAsync(string sucursal, int? idExcluido = null, CancellationToken ct = default) =>
        contexto.Tiendas.AnyAsync(t => t.Sucursal == sucursal && t.IdTienda != idExcluido, ct);

    public void Agregar(Tienda tienda) => contexto.Tiendas.Add(tienda);
}
