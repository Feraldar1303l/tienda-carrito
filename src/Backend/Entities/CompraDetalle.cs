namespace GestionTiendas.Entities;

public class CompraDetalle
{
    public int IdCompraDetalle { get; set; }
    public int IdCompra { get; set; }
    public int IdTienda { get; set; }
    public int IdArticulo { get; set; }
    public string CodigoArticulo { get; set; } = string.Empty;
    public string DescripcionArticulo { get; set; } = string.Empty;
    public string NombreSucursal { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    public Compra Compra { get; set; } = null!;
    public Tienda Tienda { get; set; } = null!;
    public Articulo Articulo { get; set; } = null!;

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
