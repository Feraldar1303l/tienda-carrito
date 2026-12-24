using System.Text;

namespace GestionTiendas.Front.Seguridad;

public class OpcionesJwt
{
    public const string Seccion = "Jwt";

    public const int BytesMinimosClave = 32;

    public string Clave { get; set; } = string.Empty;
    public string Emisor { get; set; } = "GestionTiendas";
    public string Audiencia { get; set; } = "GestionTiendas.Web";
    public int MinutosVigencia { get; set; } = 60;

    public bool ClaveValida => Encoding.UTF8.GetByteCount(Clave) >= BytesMinimosClave;
}
