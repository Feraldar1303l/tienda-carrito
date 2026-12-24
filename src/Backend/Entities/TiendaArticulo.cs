namespace GestionTiendas.Entities;

public class TiendaArticulo
{
    public int IdTienda { get; set; }
    public int IdArticulo { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public int Stock { get; set; }

    public Tienda Tienda { get; set; } = null!;
    public Articulo Articulo { get; set; } = null!;
}
