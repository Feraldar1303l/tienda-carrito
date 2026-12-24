using GestionTiendas.Business.Interfaces;
using GestionTiendas.Entities;
using GestionTiendas.Front.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/tiendas")]
[Authorize(Roles = nameof(RolCliente.Administrador))]
[Produces("application/json")]
public class TiendasController(ITiendaServicio tiendas) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<TiendaDto>> Listar(CancellationToken ct) =>
        (await tiendas.ListarAsync(ct)).Select(TiendaDto.Desde);

    [HttpGet("{id:int}")]
    [ProducesResponseType<TiendaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<TiendaDto> Obtener(int id, CancellationToken ct) =>
        TiendaDto.Desde(await tiendas.ObtenerAsync(id, ct));

    [HttpPost]
    [ProducesResponseType<TiendaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TiendaDto>> Crear(TiendaRequest request, CancellationToken ct)
    {
        var tienda = await tiendas.CrearAsync(request.AEntidad(), ct);
        return CreatedAtAction(nameof(Obtener), new { id = tienda.IdTienda }, TiendaDto.Desde(tienda));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<TiendaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<TiendaDto> Actualizar(int id, TiendaRequest request, CancellationToken ct) =>
        TiendaDto.Desde(await tiendas.ActualizarAsync(id, request.AEntidad(), ct));

    [EndpointSummary("Desactiva la sucursal. Deja de aparecer en el catálogo, pero conserva su inventario e historial.")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await tiendas.DesactivarAsync(id, ct);
        return NoContent();
    }
}
