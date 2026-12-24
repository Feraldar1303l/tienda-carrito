using System.ComponentModel.DataAnnotations;
using GestionTiendas.Business.Servicios;
using GestionTiendas.Entities;

namespace GestionTiendas.Front.Dtos;

public record CarritoDto(IReadOnlyList<CarritoDetalleDto> Detalles, int Piezas, decimal Total)
{
    public static CarritoDto Desde(Carrito c) => new(
        c.Detalles.OrderBy(d => d.IdCarritoDetalle).Select(CarritoDetalleDto.Desde).ToList(),
        c.Detalles.Sum(d => d.Cantidad),
        c.Total);
}

public record CarritoDetalleDto(
    int IdDetalle, int IdArticulo, string Codigo, string Descripcion, string? ImagenUrl,
    int IdTienda, string Sucursal, decimal PrecioUnitario, int Cantidad, decimal Subtotal,
    int StockDisponible, bool Disponible)
{
    public static CarritoDetalleDto Desde(CarritoDetalle d)
    {
        var (articulo, tienda) = (d.Inventario.Articulo, d.Inventario.Tienda);
        return new(
            d.IdCarritoDetalle, d.IdArticulo, articulo.Codigo, articulo.Descripcion, articulo.ImagenUrl,
            d.IdTienda, tienda.Sucursal, articulo.Precio, d.Cantidad, d.Subtotal,
            d.Inventario.Stock, ReglasInventario.EstaDisponible(d.Inventario, d.Cantidad));
    }
}

public record AgregarAlCarritoRequest
{
    public int IdTienda { get; init; }
    public int IdArticulo { get; init; }

    public int Cantidad { get; init; } = 1;
}

public record CambiarCantidadRequest(int Cantidad);

public record ConfirmarCompraRequest
{
    [Required(ErrorMessage = "El total esperado es obligatorio.")]
    public decimal? TotalEsperado { get; init; }
}
