using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class ClienteRepositorio(GestionTiendasContext contexto) : IClienteRepositorio
{
    public Task<List<Cliente>> ListarAsync(CancellationToken ct = default) =>
        contexto.Clientes.AsNoTracking().OrderBy(c => c.Nombre).ThenBy(c => c.Apellidos).ToListAsync(ct);

    public Task<Cliente?> ObtenerAsync(int idCliente, CancellationToken ct = default) =>
        contexto.Clientes.FirstOrDefaultAsync(c => c.IdCliente == idCliente, ct);

    public Task<Cliente?> ObtenerPorCorreoAsync(string correo, CancellationToken ct = default) =>
        contexto.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Correo == correo, ct);

    public Task<bool> ExisteCorreoAsync(string correo, int? idExcluido = null, CancellationToken ct = default) =>
        contexto.Clientes.AnyAsync(c => c.Correo == correo && c.IdCliente != idExcluido, ct);

    public void Agregar(Cliente cliente) => contexto.Clientes.Add(cliente);
}
