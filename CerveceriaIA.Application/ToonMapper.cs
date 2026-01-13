using CerveceriaIA.Domain;
using System.Text;

namespace CerveceriaIA.Application;

public class ToonMapper
{
    public static string ToToon(Cerveza cerveza)
    {
        //Token oriented Object Notation: limpio sin caracteres inncesarios 

        var sb = new StringBuilder();

        sb.AppendLine($"cerveza:");
        sb.AppendLine($" id: {cerveza.Id}");
        sb.AppendLine($" nom: {cerveza.Nombre}");
        sb.AppendLine($" est: {cerveza.Estilo}");
        sb.AppendLine($" des: {cerveza.Descripcion}");
        sb.AppendLine($" ibu: {cerveza.Ibu}");
        sb.AppendLine($" abv: {cerveza.ABV}");
        return sb.ToString();
    }
}