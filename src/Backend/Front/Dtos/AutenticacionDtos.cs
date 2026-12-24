using System.ComponentModel.DataAnnotations;

namespace GestionTiendas.Front.Dtos;

public record LoginRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    public string Correo { get; init; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Contrasena { get; init; } = string.Empty;
}

public record LoginResponse(string Token, DateTime Expira, PerfilDto Cliente);

public record PerfilDto(int IdCliente, string Nombre, string Correo, string Rol);
