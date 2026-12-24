namespace GestionTiendas.Entities;

public class CarritoDetalle
{
    public int IdCarritoDetalle { get; set; }
    public int IdCarrito { get; set; }
    public int IdTienda { get; set; }
    public int IdArticulo { get; set; }
    public int Cantidad { get; set; }

    public Carrito Carrito { get; set; } = null!;
    public TiendaArticulo Inventario { get; set; } = null!;

    public decimal Subtotal => Cantidad * Inventario.Articulo.Precio;
}
