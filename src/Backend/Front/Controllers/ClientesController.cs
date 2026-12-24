using GestionTiendas.Business.Interfaces;
using GestionTiendas.Entities;
using GestionTiendas.Front.Dtos;
using GestionTiendas.Front.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize(Roles = nameof(RolCliente.Administrador))]
[Produces("application/json")]
public class ClientesController(IClienteServicio clientes, ICompraServicio compras) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<ClienteDto>> Listar(CancellationToken ct) =>
        (await clientes.ListarAsync(ct)).Select(ClienteDto.Desde);

    [HttpGet("{id:int}")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ClienteDto> Obtener(int id, CancellationToken ct) =>
        ClienteDto.Desde(await clientes.ObtenerAsync(id, ct));

    [EndpointSummary("Historial de compras de un cliente.")]
    [HttpGet("{id:int}/compras")]
    [ProducesResponseType<IEnumerable<CompraDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IEnumerable<CompraDto>> ListarCompras(int id, CancellationToken ct)
    {
        await clientes.ObtenerAsync(id, ct);
        return (await compras.ListarPorClienteAsync(id, ct)).Select(CompraDto.Desde);
    }

    [HttpPost]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteDto>> Crear(CrearClienteRequest request, CancellationToken ct)
    {
        var cliente = await clientes.CrearAsync(request.AEntidad(), request.Contrasena, ct);
        return CreatedAtAction(nameof(Obtener), new { id = cliente.IdCliente }, ClienteDto.Desde(cliente));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ClienteDto> Actualizar(int id, ActualizarClienteRequest request, CancellationToken ct) =>
        ClienteDto.Desde(await clientes.ActualizarAsync(
            User.IdCliente(), id, request.AEntidad(request.Activo), request.Contrasena, ct));

    [EndpointSummary("Desactiva al cliente. Su historial de compras se conserva.")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await clientes.DesactivarAsync(User.IdCliente(), id, ct);
        return NoContent();
    }
}
