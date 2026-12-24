using GestionTiendas.Business.Interfaces;
using GestionTiendas.Entities;
using GestionTiendas.Front.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/inventario")]
[Authorize(Roles = nameof(RolCliente.Administrador))]
[Produces("application/json")]
public class InventarioController(IInventarioServicio inventario) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<InventarioDto>> Listar(int? idTienda, int? idArticulo, CancellationToken ct) =>
        (await inventario.ListarAsync(idTienda, idArticulo, ct)).Select(InventarioDto.Desde);

    [HttpGet("{idTienda:int}/{idArticulo:int}")]
    [ProducesResponseType<InventarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<InventarioDto> Obtener(int idTienda, int idArticulo, CancellationToken ct) =>
        InventarioDto.Desde(await inventario.ObtenerAsync(idTienda, idArticulo, ct));

    [EndpointSummary("Asigna un artículo a una sucursal con su existencia inicial.")]
    [HttpPost]
    [ProducesResponseType<InventarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<InventarioDto>> Asignar(AsignarArticuloRequest request, CancellationToken ct)
    {
        var nuevo = await inventario.AsignarAsync(request.IdTienda, request.IdArticulo, request.Stock, ct);
        return CreatedAtAction(nameof(Obtener), new { nuevo.IdTienda, nuevo.IdArticulo }, InventarioDto.Desde(nuevo));
    }

    [EndpointSummary("Ajusta la existencia de un artículo en una sucursal.")]
    [HttpPut("{idTienda:int}/{idArticulo:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Ajustar(int idTienda, int idArticulo, AjustarStockRequest request, CancellationToken ct)
    {
        await inventario.AjustarStockAsync(idTienda, idArticulo, request.StockAnterior, request.StockNuevo, ct);
        return NoContent();
    }

    [EndpointSummary("Quita el artículo de la sucursal. Requiere que su existencia sea cero.")]
    [HttpDelete("{idTienda:int}/{idArticulo:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Quitar(int idTienda, int idArticulo, CancellationToken ct)
    {
        await inventario.QuitarAsync(idTienda, idArticulo, ct);
        return NoContent();
    }
}
