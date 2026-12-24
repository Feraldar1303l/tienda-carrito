using GestionTiendas.Business.Modelos;

namespace GestionTiendas.Business.Interfaces;

public interface IPanelServicio
{
    Task<ResumenPanel> ObtenerResumenAsync(CancellationToken ct = default);
}
