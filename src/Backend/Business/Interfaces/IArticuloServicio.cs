using GestionTiendas.Entities;

namespace GestionTiendas.Business.Interfaces;

public interface IArticuloServicio
{
    Task<List<Articulo>> ListarAsync(CancellationToken ct = default);
    Task<List<Articulo>> ListarCatalogoAsync(string? buscar, int? idTienda, CancellationToken ct = default);
    Task<Articulo> ObtenerAsync(int idArticulo, CancellationToken ct = default);
    Task<Articulo> CrearAsync(Articulo articulo, CancellationToken ct = default);
    Task<Articulo> ActualizarAsync(int idArticulo, Articulo cambios, CancellationToken ct = default);
    Task DesactivarAsync(int idArticulo, CancellationToken ct = default);
}
