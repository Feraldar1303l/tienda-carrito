using GestionTiendas.Entities;

namespace GestionTiendas.Business.Interfaces;

public interface ICompraServicio
{
    Task<Compra> ConfirmarAsync(int idCliente, decimal totalEsperado, CancellationToken ct = default);

    Task<List<Compra>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default);

    Task<Compra> ObtenerAsync(int idCliente, int idCompra, CancellationToken ct = default);
}
