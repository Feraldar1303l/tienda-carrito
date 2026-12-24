using GestionTiendas.Business.Interfaces;
using GestionTiendas.Front.Dtos;
using GestionTiendas.Front.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/compras")]
[Produces("application/json")]
public class ComprasController(ICompraServicio compras) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<CompraDto>> Listar(CancellationToken ct) =>
        (await compras.ListarPorClienteAsync(User.IdCliente(), ct)).Select(CompraDto.Desde);

    [HttpGet("{id:int}")]
    [ProducesResponseType<CompraDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<CompraDto> Obtener(int id, CancellationToken ct) =>
        CompraDto.Desde(await compras.ObtenerAsync(User.IdCliente(), id, ct));
}
