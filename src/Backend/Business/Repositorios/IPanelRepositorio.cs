using GestionTiendas.Business.Modelos;

namespace GestionTiendas.Business.Repositorios;

public interface IPanelRepositorio
{
    Task<ResumenPanel> ObtenerResumenAsync(DateTime inicioMes, int umbralExistenciaBaja, CancellationToken ct = default);
}
