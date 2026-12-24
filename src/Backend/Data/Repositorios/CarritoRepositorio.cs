using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class CarritoRepositorio(GestionTiendasContext contexto) : ICarritoRepositorio
{
    public Task<Carrito?> ObtenerPorClienteAsync(int idCliente, CancellationToken ct = default) =>
        contexto.Carritos
            .Include(c => c.Detalles).ThenInclude(d => d.Inventario).ThenInclude(i => i.Articulo)
            .Include(c => c.Detalles).ThenInclude(d => d.Inventario).ThenInclude(i => i.Tienda)
            .FirstOrDefaultAsync(c => c.IdCliente == idCliente, ct);

    public void Agregar(Carrito carrito) => contexto.Carritos.Add(carrito);
}
