using GestionTiendas.Entities;

namespace GestionTiendas.Business.Repositorios;

public interface IInventarioRepositorio
{
    Task<List<TiendaArticulo>> ListarAsync(int? idTienda, int? idArticulo, CancellationToken ct = default);
    Task<TiendaArticulo?> ObtenerAsync(int idTienda, int idArticulo, CancellationToken ct = default);
    void Agregar(TiendaArticulo inventario);
    void Eliminar(TiendaArticulo inventario);

    Task<bool> DescontarAsync(int idTienda, int idArticulo, int cantidad, CancellationToken ct = default);

    Task<bool> AjustarAsync(int idTienda, int idArticulo, int stockAnterior, int stockNuevo, CancellationToken ct = default);
}
