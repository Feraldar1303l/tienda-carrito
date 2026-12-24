using System.Security.Claims;

namespace GestionTiendas.Front.Seguridad;

public static class ClaimsCliente
{
    public const string Id = "sub";
    public const string Correo = "email";
    public const string Nombre = "name";
    public const string Rol = "role";

    public static int IdCliente(this ClaimsPrincipal usuario) => int.Parse(usuario.FindFirstValue(Id)!);
}
