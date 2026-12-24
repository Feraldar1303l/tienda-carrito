using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Modelos;
using GestionTiendas.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Controllers;

[ApiController]
[Route("api/panel")]
[Authorize(Roles = nameof(RolCliente.Administrador))]
[Produces("application/json")]
public class PanelController(IPanelServicio panel) : ControllerBase
{
    [EndpointSummary("Indicadores del dashboard de administración.")]
    [HttpGet]
    public Task<ResumenPanel> Obtener(CancellationToken ct) => panel.ObtenerResumenAsync(ct);
}
