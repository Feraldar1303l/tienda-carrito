using System.ComponentModel.DataAnnotations;
using GestionTiendas.Entities;

namespace GestionTiendas.Front.Dtos;

public record TiendaDto(int IdTienda, string Sucursal, string Direccion, DateTime FechaRegistro, bool Activo)
{
    public static TiendaDto Desde(Tienda t) => new(t.IdTienda, t.Sucursal, t.Direccion, t.FechaRegistro, t.Activo);
}

public record TiendaRequest
{
    [Required(ErrorMessage = "El nombre de la sucursal es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    public string Sucursal { get; init; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(250, ErrorMessage = "La dirección admite hasta 250 caracteres.")]
    public string Direccion { get; init; } = string.Empty;

    public bool Activo { get; init; } = true;

    public Tienda AEntidad() => new() { Sucursal = Sucursal, Direccion = Direccion, Activo = Activo };
}
