using GestionTiendas.Entities;

namespace GestionTiendas.Business.Interfaces;

public interface IAutenticacionServicio
{
    Task<Cliente> ValidarCredencialesAsync(string correo, string contrasena, CancellationToken ct = default);
}
