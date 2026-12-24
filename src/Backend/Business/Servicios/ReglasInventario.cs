using GestionTiendas.Business.Excepciones;
using GestionTiendas.Entities;

namespace GestionTiendas.Business.Servicios;

public static class ReglasInventario
{
    public static void ValidarDisponibilidad(TiendaArticulo inventario, int cantidad)
    {
        if (cantidad <= 0)
            throw new ValidacionException("cantidad", "La cantidad debe ser mayor a cero.");

        var descripcion = inventario.Articulo.Descripcion;
        var sucursal = inventario.Tienda.Sucursal;

        if (!inventario.Articulo.Activo)
            throw new ConflictoException($"\"{descripcion}\" ya no está a la venta.");

        if (!inventario.Tienda.Activo)
            throw new ConflictoException($"La sucursal {sucursal} no está disponible.");

        if (inventario.Stock == 0)
            throw new ConflictoException($"\"{descripcion}\" está agotado en {sucursal}.");

        if (cantidad > inventario.Stock)
            throw new ConflictoException($"Solo hay {inventario.Stock} de \"{descripcion}\" en {sucursal}.");
    }

    public static bool EstaDisponible(TiendaArticulo inventario, int cantidad) =>
        inventario.Articulo.Activo && inventario.Tienda.Activo && cantidad > 0 && cantidad <= inventario.Stock;
}
