using GestionTiendas.Entities;

namespace GestionTiendas.Business.Interfaces;

public interface IClienteServicio
{
    Task<List<Cliente>> ListarAsync(CancellationToken ct = default);
    Task<Cliente> ObtenerAsync(int idCliente, CancellationToken ct = default);
    Task<Cliente> CrearAsync(Cliente cliente, string contrasena, CancellationToken ct = default);

    Task<Cliente> ActualizarAsync(int idUsuarioActual, int idCliente, Cliente cambios, string? nuevaContrasena, CancellationToken ct = default);

    Task DesactivarAsync(int idUsuarioActual, int idCliente, CancellationToken ct = default);
}
