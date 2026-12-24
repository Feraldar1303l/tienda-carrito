using GestionTiendas.Entities;

namespace GestionTiendas.Business.Repositorios;

public interface ICarritoRepositorio
{
    Task<Carrito?> ObtenerPorClienteAsync(int idCliente, CancellationToken ct = default);
    void Agregar(Carrito carrito);
}
