using GestionTiendas.Business.Excepciones;

namespace GestionTiendas.Business.Servicios;

internal static class Validar
{
    public static string Obligatorio(string? valor, string campo, string mensaje)
    {
        var limpio = valor?.Trim();
        return string.IsNullOrEmpty(limpio) ? throw new ValidacionException(campo, mensaje) : limpio;
    }

    public static void StockNoNegativo(int stock)
    {
        if (stock < 0)
            throw new ValidacionException("stock", "El stock no puede ser negativo.");
    }
}
