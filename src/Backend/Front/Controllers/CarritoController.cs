using GestionTiendas.Business.Interfaces;
using GestionTiendas.Front.Dtos;
using GestionTiendas.Front.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/carrito")]
[Produces("application/json")]
public class CarritoController(ICarritoServicio carrito, ICompraServicio compras) : ControllerBase
{
    [HttpGet]
    public async Task<CarritoDto> Obtener(CancellationToken ct) =>
        CarritoDto.Desde(await carrito.ObtenerAsync(User.IdCliente(), ct));

    [EndpointSummary("Agrega un artículo. Si ya estaba en el carrito, suma la cantidad.")]
    [HttpPost("detalles")]
    [ProducesResponseType<CarritoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<CarritoDto> Agregar(AgregarAlCarritoRequest request, CancellationToken ct) =>
        CarritoDto.Desde(await carrito.AgregarAsync(
            User.IdCliente(), request.IdTienda, request.IdArticulo, request.Cantidad, ct));

    [HttpPut("detalles/{idDetalle:int}")]
    [ProducesResponseType<CarritoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<CarritoDto> CambiarCantidad(int idDetalle, CambiarCantidadRequest request, CancellationToken ct) =>
        CarritoDto.Desde(await carrito.CambiarCantidadAsync(User.IdCliente(), idDetalle, request.Cantidad, ct));

    [HttpDelete("detalles/{idDetalle:int}")]
    [ProducesResponseType<CarritoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<CarritoDto> Quitar(int idDetalle, CancellationToken ct) =>
        CarritoDto.Desde(await carrito.QuitarAsync(User.IdCliente(), idDetalle, ct));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Vaciar(CancellationToken ct)
    {
        await carrito.VaciarAsync(User.IdCliente(), ct);
        return NoContent();
    }

    [EndpointSummary("Confirma la compra: registra el detalle, descuenta inventario y vacía el carrito.")]
    [HttpPost("confirmar")]
    [ProducesResponseType<CompraDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CompraDto>> Confirmar(ConfirmarCompraRequest request, CancellationToken ct)
    {
        var compra = await compras.ConfirmarAsync(User.IdCliente(), request.TotalEsperado!.Value, ct);
        return CreatedAtAction(
            nameof(ComprasController.Obtener), "Compras", new { id = compra.IdCompra }, CompraDto.Desde(compra));
    }
}
