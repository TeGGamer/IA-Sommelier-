namespace CerveceriaIA.Domain;

public class Cerveza
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = string.Empty;
    public string Estilo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int Ibu { get; set; }
    public double ABV { get; set; } 
}

