using GestionTiendas.Entities;

namespace GestionTiendas.Business.Repositorios;

public interface IArticuloRepositorio
{
    Task<List<Articulo>> ListarAsync(CancellationToken ct = default);

    Task<List<Articulo>> ListarCatalogoAsync(string? buscar, int? idTienda, CancellationToken ct = default);

    Task<Articulo?> ObtenerAsync(int idArticulo, CancellationToken ct = default);
    Task<bool> ExisteCodigoAsync(string codigo, int? idExcluido = null, CancellationToken ct = default);
    void Agregar(Articulo articulo);
}
