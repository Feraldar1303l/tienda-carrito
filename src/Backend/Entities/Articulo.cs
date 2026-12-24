namespace GestionTiendas.Entities;

public class Articulo
{
    public int IdArticulo { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string? ImagenUrl { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<TiendaArticulo> Inventario { get; set; } = [];

    public int StockTotal => Inventario.Sum(i => i.Stock);
}
