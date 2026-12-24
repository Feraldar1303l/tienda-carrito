namespace GestionTiendas.Entities;

public class Tienda
{
    public int IdTienda { get; set; }
    public string Sucursal { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<TiendaArticulo> Inventario { get; set; } = [];
}
