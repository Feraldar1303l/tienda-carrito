namespace GestionTiendas.Entities;

public class Carrito
{
    public int IdCarrito { get; set; }
    public int IdCliente { get; set; }
    public DateTime FechaActualizacion { get; set; }

    public byte[] Version { get; set; } = [];

    public Cliente Cliente { get; set; } = null!;
    public ICollection<CarritoDetalle> Detalles { get; set; } = [];

    public decimal Total => Detalles.Sum(d => d.Subtotal);
}
