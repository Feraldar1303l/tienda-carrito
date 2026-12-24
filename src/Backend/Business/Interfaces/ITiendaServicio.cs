using GestionTiendas.Entities;

namespace GestionTiendas.Business.Interfaces;

public interface ITiendaServicio
{
    Task<List<Tienda>> ListarAsync(CancellationToken ct = default);
    Task<Tienda> ObtenerAsync(int idTienda, CancellationToken ct = default);
    Task<Tienda> CrearAsync(Tienda tienda, CancellationToken ct = default);
    Task<Tienda> ActualizarAsync(int idTienda, Tienda cambios, CancellationToken ct = default);
    Task DesactivarAsync(int idTienda, CancellationToken ct = default);
}
