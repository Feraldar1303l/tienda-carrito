namespace GestionTiendas.Entities;

public class Cliente
{
    public int IdCliente { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public RolCliente Rol { get; set; } = RolCliente.Cliente;
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; } = true;

    public Carrito? Carrito { get; set; }
    public ICollection<Compra> Compras { get; set; } = [];
}
