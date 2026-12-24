using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Servicios;

namespace GestionTiendas.UnitTests;

public class ReglasInventarioTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Permite_cantidades_hasta_el_stock(int cantidad)
    {
        var existencia = Datos.Existencia(stock: 5);

        ReglasInventario.ValidarDisponibilidad(existencia, cantidad);

        Assert.True(ReglasInventario.EstaDisponible(existencia, cantidad));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Rechaza_cantidades_no_positivas(int cantidad)
    {
        var ex = Assert.Throws<ValidacionException>(
            () => ReglasInventario.ValidarDisponibilidad(Datos.Existencia(stock: 5), cantidad));

        Assert.Equal("cantidad", ex.Campo);
    }

    [Fact]
    public void Rechaza_cantidad_mayor_al_stock_e_informa_cuanto_hay()
    {
        var ex = Assert.Throws<ConflictoException>(
            () => ReglasInventario.ValidarDisponibilidad(Datos.Existencia(stock: 5), 6));

        Assert.Contains("Solo hay 5", ex.Message);
    }

    [Fact]
    public void Rechaza_articulo_agotado()
    {
        var ex = Assert.Throws<ConflictoException>(
            () => ReglasInventario.ValidarDisponibilidad(Datos.Existencia(stock: 0), 1));

        Assert.Contains("agotado", ex.Message);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Rechaza_articulo_o_sucursal_inactivos(bool articuloActivo, bool tiendaActiva)
    {
        var existencia = Datos.Existencia(stock: 5, articuloActivo: articuloActivo, tiendaActiva: tiendaActiva);

        Assert.Throws<ConflictoException>(() => ReglasInventario.ValidarDisponibilidad(existencia, 1));
        Assert.False(ReglasInventario.EstaDisponible(existencia, 1));
    }
}
