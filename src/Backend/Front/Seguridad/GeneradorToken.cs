using System.Security.Claims;
using System.Text;
using GestionTiendas.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace GestionTiendas.Front.Seguridad;

public class GeneradorToken(IOptions<OpcionesJwt> opciones, TimeProvider reloj)
{
    public (string Token, DateTime Expira) Crear(Cliente cliente)
    {
        var jwt = opciones.Value;
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var expira = ahora.AddMinutes(jwt.MinutosVigencia);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Emisor,
            Audience = jwt.Audiencia,
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = expira,
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimsCliente.Id, cliente.IdCliente.ToString()),
                new Claim(ClaimsCliente.Correo, cliente.Correo),
                new Claim(ClaimsCliente.Nombre, $"{cliente.Nombre} {cliente.Apellidos}"),
                new Claim(ClaimsCliente.Rol, cliente.Rol.ToString())
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Clave)), SecurityAlgorithms.HmacSha256)
        });

        return (token, expira);
    }
}
