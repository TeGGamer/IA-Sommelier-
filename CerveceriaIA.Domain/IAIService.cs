namespace Cerveceria.Domain;

public interface ISommelierService
{
    //el dominio aca solo sabe que recibe duda y devuelve repuesta
    Task<string> RecomendarCervezaAsync(string dudaUsuario);
}

