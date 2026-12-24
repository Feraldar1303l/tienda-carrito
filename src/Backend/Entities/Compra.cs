namespace GestionTiendas.Entities;

public class Compra
{
    public int IdCompra { get; set; }
    public int IdCliente { get; set; }
    public DateTime FechaCompra { get; set; }
    public decimal Total { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public ICollection<CompraDetalle> Detalles { get; set; } = [];
}
