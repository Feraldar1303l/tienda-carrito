using GestionTiendas.Entities;

namespace GestionTiendas.Business.Interfaces;

public interface IInventarioServicio
{
    Task<List<TiendaArticulo>> ListarAsync(int? idTienda, int? idArticulo, CancellationToken ct = default);
    Task<TiendaArticulo> ObtenerAsync(int idTienda, int idArticulo, CancellationToken ct = default);
    Task<TiendaArticulo> AsignarAsync(int idTienda, int idArticulo, int stock, CancellationToken ct = default);
    Task AjustarStockAsync(int idTienda, int idArticulo, int stockAnterior, int stockNuevo, CancellationToken ct = default);
    Task QuitarAsync(int idTienda, int idArticulo, CancellationToken ct = default);
}
