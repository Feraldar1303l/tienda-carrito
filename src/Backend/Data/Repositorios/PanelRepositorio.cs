using GestionTiendas.Business.Modelos;
using GestionTiendas.Business.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class PanelRepositorio(GestionTiendasContext contexto) : IPanelRepositorio
{
    public async Task<ResumenPanel> ObtenerResumenAsync(
        DateTime inicioMes, int umbralExistenciaBaja, CancellationToken ct = default)
    {
        var comprasDelMes = contexto.Compras.Where(c => c.FechaCompra >= inicioMes);

        var existenciasBajas = await contexto.TiendaArticulo
            .Where(i => i.Stock <= umbralExistenciaBaja && i.Tienda.Activo && i.Articulo.Activo)
            .OrderBy(i => i.Stock).ThenBy(i => i.Articulo.Descripcion)
            .Take(8)
            .Select(i => new ExistenciaBaja(
                i.IdTienda, i.Tienda.Sucursal, i.IdArticulo, i.Articulo.Codigo, i.Articulo.Descripcion, i.Stock))
            .ToListAsync(ct);

        var recientes = await contexto.Compras
            .OrderByDescending(c => c.FechaCompra)
            .Take(6)
            .Select(c => new CompraReciente(
                c.IdCompra, c.Cliente.Nombre + " " + c.Cliente.Apellidos, c.FechaCompra,
                c.Detalles.Sum(d => d.Cantidad), c.Total))
            .ToListAsync(ct);

        return new ResumenPanel(
            await contexto.Clientes.CountAsync(c => c.Activo, ct),
            await contexto.Tiendas.CountAsync(t => t.Activo, ct),
            await contexto.Articulos.CountAsync(a => a.Activo, ct),
            await comprasDelMes.CountAsync(ct),
            await comprasDelMes.SumAsync(c => c.Total, ct),
            existenciasBajas,
            recientes);
    }
}
