using GestionTiendas.Business.Interfaces;
using GestionTiendas.Entities;
using GestionTiendas.Front.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/articulos")]
[Authorize(Roles = nameof(RolCliente.Administrador))]
[Produces("application/json")]
public class ArticulosController(IArticuloServicio articulos) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<ArticuloDto>> Listar(CancellationToken ct) =>
        (await articulos.ListarAsync(ct)).Select(ArticuloDto.Desde);

    [HttpGet("{id:int}")]
    [ProducesResponseType<ArticuloDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ArticuloDto> Obtener(int id, CancellationToken ct) =>
        ArticuloDto.Desde(await articulos.ObtenerAsync(id, ct));

    [HttpPost]
    [ProducesResponseType<ArticuloDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ArticuloDto>> Crear(ArticuloRequest request, CancellationToken ct)
    {
        var articulo = await articulos.CrearAsync(request.AEntidad(), ct);
        return CreatedAtAction(nameof(Obtener), new { id = articulo.IdArticulo }, ArticuloDto.Desde(articulo));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ArticuloDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ArticuloDto> Actualizar(int id, ArticuloRequest request, CancellationToken ct) =>
        ArticuloDto.Desde(await articulos.ActualizarAsync(id, request.AEntidad(), ct));

    [EndpointSummary("Desactiva el artículo. Deja de venderse, pero sigue en las compras ya registradas.")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await articulos.DesactivarAsync(id, ct);
        return NoContent();
    }
}
