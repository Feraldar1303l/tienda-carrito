using GestionTiendas.Entities;

namespace GestionTiendas.Business.Repositorios;

public interface ICompraRepositorio
{
    Task<List<Compra>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default);
    Task<Compra?> ObtenerAsync(int idCompra, CancellationToken ct = default);
    void Agregar(Compra compra);
}
