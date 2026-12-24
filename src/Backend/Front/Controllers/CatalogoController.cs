using GestionTiendas.Business.Interfaces;
using GestionTiendas.Front.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/catalogo")]
[Produces("application/json")]
public class CatalogoController(IArticuloServicio articulos) : ControllerBase
{
    [EndpointSummary("Artículos a la venta con su existencia por sucursal.")]
    [HttpGet]
    public async Task<IEnumerable<CatalogoArticuloDto>> Listar(string? buscar, int? idTienda, CancellationToken ct) =>
        (await articulos.ListarCatalogoAsync(buscar, idTienda, ct)).Select(CatalogoArticuloDto.Desde);
}
