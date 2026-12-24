using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Interfaces;
using GestionTiendas.Business.Repositorios;
using GestionTiendas.Entities;

namespace GestionTiendas.Business.Servicios;

public class TiendaServicio(ITiendaRepositorio tiendas, IUnidadTrabajo unidadTrabajo) : ITiendaServicio
{
    public Task<List<Tienda>> ListarAsync(CancellationToken ct = default) => tiendas.ListarAsync(ct);

    public async Task<Tienda> ObtenerAsync(int idTienda, CancellationToken ct = default) =>
        await tiendas.ObtenerAsync(idTienda, ct)
        ?? throw new NoEncontradoException("La tienda no existe.");

    public async Task<Tienda> CrearAsync(Tienda tienda, CancellationToken ct = default)
    {
        await CopiarDatosAsync(tienda, tienda, null, ct);
        tiendas.Agregar(tienda);
        await unidadTrabajo.GuardarAsync(ct);
        return tienda;
    }

    public async Task<Tienda> ActualizarAsync(int idTienda, Tienda cambios, CancellationToken ct = default)
    {
        var tienda = await ObtenerAsync(idTienda, ct);
        await CopiarDatosAsync(cambios, tienda, idTienda, ct);
        tienda.Activo = cambios.Activo;
        await unidadTrabajo.GuardarAsync(ct);
        return tienda;
    }

    public async Task DesactivarAsync(int idTienda, CancellationToken ct = default)
    {
        var tienda = await ObtenerAsync(idTienda, ct);
        tienda.Activo = false;
        await unidadTrabajo.GuardarAsync(ct);
    }

    private async Task CopiarDatosAsync(Tienda origen, Tienda destino, int? idExcluido, CancellationToken ct)
    {
        var sucursal = Validar.Obligatorio(origen.Sucursal, "sucursal", "El nombre de la sucursal es obligatorio.");
        destino.Direccion = Validar.Obligatorio(origen.Direccion, "direccion", "La dirección es obligatoria.");

        if (await tiendas.ExisteSucursalAsync(sucursal, idExcluido, ct))
            throw new ConflictoException($"Ya existe una sucursal llamada {sucursal}.");

        destino.Sucursal = sucursal;
    }
}
