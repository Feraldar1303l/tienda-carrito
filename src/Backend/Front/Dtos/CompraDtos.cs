using GestionTiendas.Entities;

namespace GestionTiendas.Front.Dtos;

public record CompraDto(int IdCompra, DateTime FechaCompra, decimal Total, int Piezas, IReadOnlyList<CompraDetalleDto> Detalles)
{
    public static CompraDto Desde(Compra c) => new(
        c.IdCompra, c.FechaCompra, c.Total, c.Detalles.Sum(d => d.Cantidad),
        c.Detalles.OrderBy(d => d.IdCompraDetalle).Select(CompraDetalleDto.Desde).ToList());
}

public record CompraDetalleDto(
    int IdArticulo, string Codigo, string Descripcion, string Sucursal,
    int Cantidad, decimal PrecioUnitario, decimal Subtotal)
{
    public static CompraDetalleDto Desde(CompraDetalle d) => new(
        d.IdArticulo, d.CodigoArticulo, d.DescripcionArticulo, d.NombreSucursal,
        d.Cantidad, d.PrecioUnitario, d.Subtotal);
}
