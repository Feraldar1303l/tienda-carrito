using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class ArticuloRepositorio(GestionTiendasContext contexto) : IArticuloRepositorio
{
    public Task<List<Articulo>> ListarAsync(CancellationToken ct = default) =>
        contexto.Articulos.AsNoTracking().Include(a => a.Inventario).OrderBy(a => a.Descripcion).ToListAsync(ct);

    public Task<List<Articulo>> ListarCatalogoAsync(string? buscar, int? idTienda, CancellationToken ct = default)
    {
        var consulta = contexto.Articulos.AsNoTracking().Where(a => a.Activo);

        if (buscar is not null)
            consulta = consulta.Where(a => a.Descripcion.Contains(buscar) || a.Codigo.Contains(buscar));

        if (idTienda is not null)
            consulta = consulta.Where(a => a.Inventario.Any(i => i.IdTienda == idTienda && i.Tienda.Activo));

        return consulta
            .Include(a => a.Inventario.Where(i => i.Tienda.Activo && (idTienda == null || i.IdTienda == idTienda)))
            .ThenInclude(i => i.Tienda)
            .OrderBy(a => a.Descripcion)
            .ToListAsync(ct);
    }

    public Task<Articulo?> ObtenerAsync(int idArticulo, CancellationToken ct = default) =>
        contexto.Articulos.Include(a => a.Inventario).FirstOrDefaultAsync(a => a.IdArticulo == idArticulo, ct);

    public Task<bool> ExisteCodigoAsync(string codigo, int? idExcluido = null, CancellationToken ct = default) =>
        contexto.Articulos.AnyAsync(a => a.Codigo == codigo && a.IdArticulo != idExcluido, ct);

    public void Agregar(Articulo articulo) => contexto.Articulos.Add(articulo);
}
