namespace GestionTiendas.Business.Modelos;

public record ResumenPanel(
    int ClientesActivos,
    int TiendasActivas,
    int ArticulosActivos,
    int ComprasDelMes,
    decimal VentasDelMes,
    IReadOnlyList<ExistenciaBaja> ExistenciasBajas,
    IReadOnlyList<CompraReciente> ComprasRecientes);

public record ExistenciaBaja(int IdTienda, string Sucursal, int IdArticulo, string Codigo, string Descripcion, int Stock);

public record CompraReciente(int IdCompra, string Cliente, DateTime FechaCompra, int Piezas, decimal Total);
