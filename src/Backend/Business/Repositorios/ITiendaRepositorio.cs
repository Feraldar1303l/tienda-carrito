using GestionTiendas.Entities;

namespace GestionTiendas.Business.Repositorios;

public interface ITiendaRepositorio
{
    Task<List<Tienda>> ListarAsync(CancellationToken ct = default);
    Task<Tienda?> ObtenerAsync(int idTienda, CancellationToken ct = default);
    Task<bool> ExisteSucursalAsync(string sucursal, int? idExcluido = null, CancellationToken ct = default);
    void Agregar(Tienda tienda);
}
