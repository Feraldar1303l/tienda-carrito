using System.ComponentModel.DataAnnotations;
using GestionTiendas.Entities;

namespace GestionTiendas.Front.Dtos;

public record ArticuloDto(
    int IdArticulo, string Codigo, string Descripcion, decimal Precio, string? ImagenUrl,
    int Stock, DateTime FechaRegistro, bool Activo)
{
    public static ArticuloDto Desde(Articulo a) =>
        new(a.IdArticulo, a.Codigo, a.Descripcion, a.Precio, a.ImagenUrl, a.StockTotal, a.FechaRegistro, a.Activo);
}

public record ArticuloRequest
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(30, ErrorMessage = "El código admite hasta 30 caracteres.")]
    public string Codigo { get; init; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(200, ErrorMessage = "La descripción admite hasta 200 caracteres.")]
    public string Descripcion { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El precio debe ser mayor a cero y menor a 10 millones.")]
    public decimal Precio { get; init; }

    [StringLength(500, ErrorMessage = "La URL admite hasta 500 caracteres.")]
    [RegularExpression(@"^(https?://|/(?!/))\S+$", ErrorMessage = "La imagen debe ser una URL http(s) o una ruta que inicie con /.")]
    public string? ImagenUrl { get; init; }

    public bool Activo { get; init; } = true;

    public Articulo AEntidad() => new()
    {
        Codigo = Codigo,
        Descripcion = Descripcion,
        Precio = Precio,
        ImagenUrl = ImagenUrl,
        Activo = Activo
    };
}

public record CatalogoArticuloDto(
    int IdArticulo, string Codigo, string Descripcion, decimal Precio, string? ImagenUrl,
    IReadOnlyList<DisponibilidadDto> Sucursales)
{
    public static CatalogoArticuloDto Desde(Articulo a) => new(
        a.IdArticulo, a.Codigo, a.Descripcion, a.Precio, a.ImagenUrl,
        a.Inventario.OrderBy(i => i.Tienda.Sucursal)
            .Select(i => new DisponibilidadDto(i.IdTienda, i.Tienda.Sucursal, i.Stock)).ToList());
}

public record DisponibilidadDto(int IdTienda, string Sucursal, int Stock);
