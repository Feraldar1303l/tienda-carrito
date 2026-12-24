using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.AspNetCore.Identity;

namespace GestionTiendas.Business.Servicios;

public class AutenticacionServicio(
    IClienteRepositorio clientes,
    IPasswordHasher<Cliente> hasher) : IAutenticacionServicio
{
    public async Task<Cliente> ValidarCredencialesAsync(string correo, string contrasena, CancellationToken ct = default)
    {
        var cliente = await clientes.ObtenerPorCorreoAsync(correo.Trim().ToLowerInvariant(), ct);

        if (cliente is null || !cliente.Activo)
            throw new CredencialesInvalidasException();

        if (hasher.VerifyHashedPassword(cliente, cliente.ContrasenaHash, contrasena) == PasswordVerificationResult.Failed)
            throw new CredencialesInvalidasException();

        return cliente;
    }
}
