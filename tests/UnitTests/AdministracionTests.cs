using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Business.Servicios;
using GestionTiendas.Entities;
using Microsoft.AspNetCore.Identity;
using NSubstitute;

namespace GestionTiendas.UnitTests;

public class ArticuloServicioTests
{
    private readonly IArticuloRepositorio _articulos = Substitute.For<IArticuloRepositorio>();
    private readonly ArticuloServicio _servicio;

    public ArticuloServicioTests() => _servicio = new ArticuloServicio(_articulos, Datos.UnidadTrabajo());

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("10.999")]
    public async Task Rechaza_precios_no_validos(string precio)
    {
        var articulo = new Articulo { Codigo = "A", Descripcion = "B", Precio = decimal.Parse(precio, System.Globalization.CultureInfo.InvariantCulture) };

        var ex = await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(articulo));

        Assert.Equal("precio", ex.Campo);
    }

    [Fact]
    public async Task Rechaza_descripcion_en_blanco() =>
        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.CrearAsync(new Articulo { Codigo = "A", Descripcion = "   ", Precio = 1 }));

    [Fact]
    public async Task Normaliza_el_codigo_y_rechaza_duplicados()
    {
        _articulos.ExisteCodigoAsync("TAZ-001", null).Returns(true);

        await Assert.ThrowsAsync<ConflictoException>(
            () => _servicio.CrearAsync(new Articulo { Codigo = " taz-001 ", Descripcion = "Taza", Precio = 10 }));
    }

    [Fact]
    public void El_stock_del_articulo_es_la_suma_de_sus_sucursales()
    {
        var articulo = new Articulo { Inventario = [Datos.Existencia(3), Datos.Existencia(4, idTienda: 2)] };

        Assert.Equal(7, articulo.StockTotal);
    }
}

public class ClienteServicioTests
{
    private readonly IClienteRepositorio _clientes = Substitute.For<IClienteRepositorio>();
    private readonly PasswordHasher<Cliente> _hasher = new();
    private readonly ClienteServicio _servicio;

    public ClienteServicioTests() => _servicio = new ClienteServicio(_clientes, Datos.UnidadTrabajo(), _hasher);

    [Fact]
    public async Task Crear_guarda_la_contrasena_como_hash_y_el_correo_en_minusculas()
    {
        var cliente = await _servicio.CrearAsync(Nuevo(" Ana@Example.com "), "Secreta123");

        Assert.Equal("ana@example.com", cliente.Correo);
        Assert.DoesNotContain("Secreta123", cliente.ContrasenaHash);
        Assert.Equal(PasswordVerificationResult.Success,
            _hasher.VerifyHashedPassword(cliente, cliente.ContrasenaHash, "Secreta123"));
    }

    [Fact]
    public async Task Rechaza_correo_duplicado()
    {
        _clientes.ExisteCorreoAsync("ana@example.com", null).Returns(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.CrearAsync(Nuevo("ana@example.com"), "Secreta123"));
    }

    [Fact]
    public async Task Rechaza_contrasena_corta() =>
        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(Nuevo("ana@example.com"), "corta"));

    [Fact]
    public async Task Actualizar_sin_contrasena_conserva_la_actual()
    {
        var existente = Nuevo("ana@example.com");
        existente.ContrasenaHash = "hash-actual";
        _clientes.ObtenerAsync(5).Returns(existente);

        await _servicio.ActualizarAsync(1, 5, Nuevo("ana@example.com"), null);

        Assert.Equal("hash-actual", existente.ContrasenaHash);
    }

    [Fact]
    public async Task Un_administrador_no_puede_quitarse_su_propio_acceso()
    {
        var admin = Nuevo("admin@example.com");
        admin.Rol = RolCliente.Administrador;
        _clientes.ObtenerAsync(1).Returns(admin);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.DesactivarAsync(1, 1));
        await Assert.ThrowsAsync<ConflictoException>(
            () => _servicio.ActualizarAsync(1, 1, Nuevo("admin@example.com"), null));
    }

    private static Cliente Nuevo(string correo) =>
        new() { Nombre = "Ana", Apellidos = "Ruiz", Direccion = "Calle 1", Correo = correo };
}

public class AutenticacionServicioTests
{
    private readonly IClienteRepositorio _clientes = Substitute.For<IClienteRepositorio>();
    private readonly PasswordHasher<Cliente> _hasher = new();
    private readonly AutenticacionServicio _servicio;

    public AutenticacionServicioTests() => _servicio = new AutenticacionServicio(_clientes, _hasher);

    [Fact]
    public async Task Acepta_credenciales_correctas()
    {
        var cliente = ConCliente(activo: true);

        Assert.Same(cliente, await _servicio.ValidarCredencialesAsync("ANA@example.com", "Secreta123"));
    }

    [Theory]
    [InlineData("ana@example.com", "otra", true)]
    [InlineData("nadie@example.com", "Secreta123", true)]
    [InlineData("ana@example.com", "Secreta123", false)]
    public async Task Rechaza_contrasena_incorrecta_correo_desconocido_y_cuenta_inactiva(
        string correo, string contrasena, bool activo)
    {
        ConCliente(activo);

        await Assert.ThrowsAsync<CredencialesInvalidasException>(
            () => _servicio.ValidarCredencialesAsync(correo, contrasena));
    }

    private Cliente ConCliente(bool activo)
    {
        var cliente = new Cliente { Correo = "ana@example.com", Activo = activo };
        cliente.ContrasenaHash = _hasher.HashPassword(cliente, "Secreta123");
        _clientes.ObtenerPorCorreoAsync("ana@example.com").Returns(cliente);
        return cliente;
    }
}

public class InventarioServicioTests
{
    private readonly IInventarioRepositorio _inventario = Substitute.For<IInventarioRepositorio>();
    private readonly ITiendaServicio _tiendas = Substitute.For<ITiendaServicio>();
    private readonly IArticuloServicio _articulos = Substitute.For<IArticuloServicio>();
    private readonly InventarioServicio _servicio;

    public InventarioServicioTests()
    {
        _tiendas.ObtenerAsync(1).Returns(new Tienda { IdTienda = 1, Sucursal = "Centro" });
        _articulos.ObtenerAsync(1).Returns(new Articulo { IdArticulo = 1, Descripcion = "Taza" });
        _servicio = new InventarioServicio(_inventario, _tiendas, _articulos, Datos.UnidadTrabajo());
    }

    [Fact]
    public async Task Rechaza_stock_negativo()
    {
        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.AsignarAsync(1, 1, -1));
        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.AjustarStockAsync(1, 1, 5, -1));
    }

    [Fact]
    public async Task Rechaza_asignar_dos_veces_el_mismo_articulo()
    {
        _inventario.ObtenerAsync(1, 1).Returns(Datos.Existencia(3));

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.AsignarAsync(1, 1, 5));
    }

    [Fact]
    public async Task Rechaza_el_ajuste_si_la_existencia_cambio_entre_tanto()
    {
        _inventario.ObtenerAsync(1, 1).Returns(Datos.Existencia(3));
        _inventario.AjustarAsync(1, 1, 5, 10).Returns(false);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.AjustarStockAsync(1, 1, 5, 10));
    }

    [Fact]
    public async Task No_permite_quitar_un_articulo_con_existencias()
    {
        _inventario.ObtenerAsync(1, 1).Returns(Datos.Existencia(3));

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.QuitarAsync(1, 1));

        _inventario.DidNotReceiveWithAnyArgs().Eliminar(default!);
    }
}
