using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Modelos;
using GestionTiendas.Business.Repositorios;

namespace GestionTiendas.Business.Servicios;

public class PanelServicio(IPanelRepositorio panel, TimeProvider reloj) : IPanelServicio
{
    private const int UmbralExistenciaBaja = 5;

    public Task<ResumenPanel> ObtenerResumenAsync(CancellationToken ct = default)
    {
        var hoy = reloj.GetUtcNow().UtcDateTime;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        return panel.ObtenerResumenAsync(inicioMes, UmbralExistenciaBaja, ct);
    }
}
