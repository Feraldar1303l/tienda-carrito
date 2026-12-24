using System.ComponentModel.DataAnnotations;
using GestionTiendas.Entities;

namespace GestionTiendas.Front.Dtos;

public record InventarioDto(
    int IdTienda, string Sucursal, int IdArticulo, string Codigo, string Descripcion,
    int Stock, DateTime FechaAsignacion)
{
    public static InventarioDto Desde(TiendaArticulo i) => new(
        i.IdTienda, i.Tienda.Sucursal, i.IdArticulo, i.Articulo.Codigo, i.Articulo.Descripcion,
        i.Stock, i.FechaAsignacion);
}

public record AsignarArticuloRequest
{
    public int IdTienda { get; init; }
    public int IdArticulo { get; init; }

    [Range(0, 1_000_000, ErrorMessage = "El stock debe estar entre 0 y 1,000,000.")]
    public int Stock { get; init; }
}

public record AjustarStockRequest
{
    public int StockAnterior { get; init; }

    [Range(0, 1_000_000, ErrorMessage = "El stock debe estar entre 0 y 1,000,000.")]
    public int StockNuevo { get; init; }
}
