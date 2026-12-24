using System.ComponentModel.DataAnnotations;
using GestionTiendas.Entities;

namespace GestionTiendas.Front.Dtos;

public record ClienteDto(
    int IdCliente, string Nombre, string Apellidos, string Direccion, string Correo,
    RolCliente Rol, DateTime FechaRegistro, bool Activo)
{
    public static ClienteDto Desde(Cliente c) =>
        new(c.IdCliente, c.Nombre, c.Apellidos, c.Direccion, c.Correo, c.Rol, c.FechaRegistro, c.Activo);
}

public abstract record ClienteDatosRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(150, ErrorMessage = "Los apellidos admiten hasta 150 caracteres.")]
    public string Apellidos { get; init; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(250, ErrorMessage = "La dirección admite hasta 250 caracteres.")]
    public string Direccion { get; init; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(254, ErrorMessage = "El correo admite hasta 254 caracteres.")]
    public string Correo { get; init; } = string.Empty;

    [EnumDataType(typeof(RolCliente), ErrorMessage = "El rol no es válido.")]
    public RolCliente Rol { get; init; } = RolCliente.Cliente;

    public Cliente AEntidad(bool activo = true) => new()
    {
        Nombre = Nombre,
        Apellidos = Apellidos,
        Direccion = Direccion,
        Correo = Correo,
        Rol = Rol,
        Activo = activo
    };
}

public record CrearClienteRequest : ClienteDatosRequest
{
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, ErrorMessage = "La contraseña admite hasta 100 caracteres.")]
    public string Contrasena { get; init; } = string.Empty;
}

public record ActualizarClienteRequest : ClienteDatosRequest
{
    [StringLength(100, ErrorMessage = "La contraseña admite hasta 100 caracteres.")]
    public string? Contrasena { get; init; }

    public bool Activo { get; init; } = true;
}
