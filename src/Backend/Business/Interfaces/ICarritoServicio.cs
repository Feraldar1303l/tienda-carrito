using GestionTiendas.Entities;

namespace GestionTiendas.Business.Interfaces;

public interface ICarritoServicio
{
    Task<Carrito> ObtenerAsync(int idCliente, CancellationToken ct = default);
    Task<Carrito> AgregarAsync(int idCliente, int idTienda, int idArticulo, int cantidad, CancellationToken ct = default);
    Task<Carrito> CambiarCantidadAsync(int idCliente, int idDetalle, int cantidad, CancellationToken ct = default);
    Task<Carrito> QuitarAsync(int idCliente, int idDetalle, CancellationToken ct = default);
    Task VaciarAsync(int idCliente, CancellationToken ct = default);
}
