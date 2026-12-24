using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;
using Microsoft.AspNetCore.Identity;

namespace GestionTiendas.Business.Servicios;

public class ClienteServicio(
    IClienteRepositorio clientes,
    IUnidadTrabajo unidadTrabajo,
    IPasswordHasher<Cliente> hasher) : IClienteServicio
{
    private const int LongitudMinimaContrasena = 8;

    public Task<List<Cliente>> ListarAsync(CancellationToken ct = default) => clientes.ListarAsync(ct);

    public async Task<Cliente> ObtenerAsync(int idCliente, CancellationToken ct = default) =>
        await clientes.ObtenerAsync(idCliente, ct)
        ?? throw new NoEncontradoException("El cliente no existe.");

    public async Task<Cliente> CrearAsync(Cliente cliente, string contrasena, CancellationToken ct = default)
    {
        await CopiarDatosAsync(cliente, cliente, null, ct);
        EstablecerContrasena(cliente, contrasena);

        clientes.Agregar(cliente);
        await unidadTrabajo.GuardarAsync(ct);
        return cliente;
    }

    public async Task<Cliente> ActualizarAsync(
        int idUsuarioActual, int idCliente, Cliente cambios, string? nuevaContrasena, CancellationToken ct = default)
    {
        var cliente = await ObtenerAsync(idCliente, ct);

        if (idUsuarioActual == idCliente && (!cambios.Activo || cambios.Rol != cliente.Rol))
            throw new ConflictoException("No puedes desactivar ni cambiar el rol de tu propia cuenta.");

        await CopiarDatosAsync(cambios, cliente, idCliente, ct);
        cliente.Rol = cambios.Rol;
        cliente.Activo = cambios.Activo;

        if (!string.IsNullOrEmpty(nuevaContrasena))
            EstablecerContrasena(cliente, nuevaContrasena);

        await unidadTrabajo.GuardarAsync(ct);
        return cliente;
    }

    public async Task DesactivarAsync(int idUsuarioActual, int idCliente, CancellationToken ct = default)
    {
        if (idUsuarioActual == idCliente)
            throw new ConflictoException("No puedes desactivar tu propia cuenta.");

        var cliente = await ObtenerAsync(idCliente, ct);
        cliente.Activo = false;
        await unidadTrabajo.GuardarAsync(ct);
    }

    private async Task CopiarDatosAsync(Cliente origen, Cliente destino, int? idExcluido, CancellationToken ct)
    {
        var correo = Validar.Obligatorio(origen.Correo, "correo", "El correo es obligatorio.").ToLowerInvariant();

        destino.Nombre = Validar.Obligatorio(origen.Nombre, "nombre", "El nombre es obligatorio.");
        destino.Apellidos = Validar.Obligatorio(origen.Apellidos, "apellidos", "Los apellidos son obligatorios.");
        destino.Direccion = Validar.Obligatorio(origen.Direccion, "direccion", "La dirección es obligatoria.");

        if (await clientes.ExisteCorreoAsync(correo, idExcluido, ct))
            throw new ConflictoException($"Ya existe un cliente con el correo {correo}.");

        destino.Correo = correo;
    }

    private void EstablecerContrasena(Cliente cliente, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < LongitudMinimaContrasena)
            throw new ValidacionException("contrasena", $"La contraseña debe tener al menos {LongitudMinimaContrasena} caracteres.");

        cliente.ContrasenaHash = hasher.HashPassword(cliente, contrasena);
    }
}
