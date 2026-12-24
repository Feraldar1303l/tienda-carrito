using GestionTiendas.Business.Interfaces;
using GestionTiendas.Front.Dtos;
using GestionTiendas.Front.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(IAutenticacionServicio autenticacion, GeneradorToken generador) : ControllerBase
{
    [EndpointSummary("Valida correo y contraseña y devuelve un JWT.")]
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<LoginResponse> Login(LoginRequest request, CancellationToken ct)
    {
        var cliente = await autenticacion.ValidarCredencialesAsync(request.Correo, request.Contrasena, ct);
        var (token, expira) = generador.Crear(cliente);

        return new LoginResponse(token, expira, new PerfilDto(
            cliente.IdCliente, $"{cliente.Nombre} {cliente.Apellidos}", cliente.Correo, cliente.Rol.ToString()));
    }

    [EndpointSummary("Datos del cliente autenticado, tomados de los claims del token.")]
    [HttpGet("perfil")]
    public PerfilDto Perfil() => new(
        User.IdCliente(),
        User.FindFirst(ClaimsCliente.Nombre)!.Value,
        User.FindFirst(ClaimsCliente.Correo)!.Value,
        User.FindFirst(ClaimsCliente.Rol)!.Value);
}
