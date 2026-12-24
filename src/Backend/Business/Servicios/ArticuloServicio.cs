using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;

namespace GestionTiendas.Business.Servicios;

public class ArticuloServicio(IArticuloRepositorio articulos, IUnidadTrabajo unidadTrabajo) : IArticuloServicio
{
    public Task<List<Articulo>> ListarAsync(CancellationToken ct = default) => articulos.ListarAsync(ct);

    public Task<List<Articulo>> ListarCatalogoAsync(string? buscar, int? idTienda, CancellationToken ct = default) =>
        articulos.ListarCatalogoAsync(string.IsNullOrWhiteSpace(buscar) ? null : buscar.Trim(), idTienda, ct);

    public async Task<Articulo> ObtenerAsync(int idArticulo, CancellationToken ct = default) =>
        await articulos.ObtenerAsync(idArticulo, ct)
        ?? throw new NoEncontradoException("El artículo no existe.");

    public async Task<Articulo> CrearAsync(Articulo articulo, CancellationToken ct = default)
    {
        await CopiarDatosAsync(articulo, articulo, null, ct);
        articulos.Agregar(articulo);
        await unidadTrabajo.GuardarAsync(ct);
        return articulo;
    }

    public async Task<Articulo> ActualizarAsync(int idArticulo, Articulo cambios, CancellationToken ct = default)
    {
        var articulo = await ObtenerAsync(idArticulo, ct);
        await CopiarDatosAsync(cambios, articulo, idArticulo, ct);
        articulo.Activo = cambios.Activo;
        await unidadTrabajo.GuardarAsync(ct);
        return articulo;
    }

    public async Task DesactivarAsync(int idArticulo, CancellationToken ct = default)
    {
        var articulo = await ObtenerAsync(idArticulo, ct);
        articulo.Activo = false;
        await unidadTrabajo.GuardarAsync(ct);
    }

    private async Task CopiarDatosAsync(Articulo origen, Articulo destino, int? idExcluido, CancellationToken ct)
    {
        var codigo = Validar.Obligatorio(origen.Codigo, "codigo", "El código es obligatorio.").ToUpperInvariant();
        destino.Descripcion = Validar.Obligatorio(origen.Descripcion, "descripcion", "La descripción es obligatoria.");

        if (origen.Precio <= 0)
            throw new ValidacionException("precio", "El precio debe ser mayor a cero.");

        if (decimal.Round(origen.Precio, 2) != origen.Precio)
            throw new ValidacionException("precio", "El precio admite como máximo dos decimales.");

        if (await articulos.ExisteCodigoAsync(codigo, idExcluido, ct))
            throw new ConflictoException($"Ya existe un artículo con el código {codigo}.");

        destino.Codigo = codigo;
        destino.Precio = origen.Precio;
        destino.ImagenUrl = string.IsNullOrWhiteSpace(origen.ImagenUrl) ? null : origen.ImagenUrl.Trim();
    }
}
