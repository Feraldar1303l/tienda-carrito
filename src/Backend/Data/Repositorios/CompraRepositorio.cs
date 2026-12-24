using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class CompraRepositorio(GestionTiendasContext contexto) : ICompraRepositorio
{
    public Task<List<Compra>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default) =>
        contexto.Compras.AsNoTracking()
            .Include(c => c.Detalles)
            .Where(c => c.IdCliente == idCliente)
            .OrderByDescending(c => c.FechaCompra)
            .ToListAsync(ct);

    public Task<Compra?> ObtenerAsync(int idCompra, CancellationToken ct = default) =>
        contexto.Compras.AsNoTracking()
            .Include(c => c.Detalles)
            .FirstOrDefaultAsync(c => c.IdCompra == idCompra, ct);

    public void Agregar(Compra compra) => contexto.Compras.Add(compra);
}
