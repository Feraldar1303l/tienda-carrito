namespace GestionTiendas.Business.Excepciones;

public abstract class ReglaNegocioException(string mensaje) : Exception(mensaje);

public class ValidacionException(string campo, string mensaje) : ReglaNegocioException(mensaje)
{
    public string Campo { get; } = campo;
}

public class NoEncontradoException(string mensaje) : ReglaNegocioException(mensaje);

public class ConflictoException(string mensaje) : ReglaNegocioException(mensaje);

public class CredencialesInvalidasException()
    : ReglaNegocioException("El correo o la contraseña no son correctos.");
