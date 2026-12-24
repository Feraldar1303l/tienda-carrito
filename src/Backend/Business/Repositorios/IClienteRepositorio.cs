using GestionTiendas.Entities;

namespace GestionTiendas.Business.Repositorios;

public interface IClienteRepositorio
{
    Task<List<Cliente>> ListarAsync(CancellationToken ct = default);
    Task<Cliente?> ObtenerAsync(int idCliente, CancellationToken ct = default);
    Task<Cliente?> ObtenerPorCorreoAsync(string correo, CancellationToken ct = default);
    Task<bool> ExisteCorreoAsync(string correo, int? idExcluido = null, CancellationToken ct = default);
    void Agregar(Cliente cliente);
}
