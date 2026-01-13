using Cerveceria.Domain;
using CerveceriaIA.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

// Configurar inyección de dependencias
var serviceCollection = new ServiceCollection();
serviceCollection.AddSingleton<ISommelierService, OllamaSommelierService>();
var serviceProvider = serviceCollection.BuildServiceProvider();

// Obtener el servicio
var sommelier = serviceProvider.GetRequiredService<ISommelierService>();

Console.WriteLine("🍺 Bienvenido al Sommelier de Cervezas de Medellín 🍺");
Console.WriteLine("Escribe 'salir' para terminar.");

while (true)
{
    Console.Write("\n¿Qué deseas saber? ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input) || input.ToLower() == "salir")
        break;

    Console.WriteLine("\nPensando... 🧠");
    
    try 
    {
        var respuesta = await sommelier.RecomendarCervezaAsync(input);
        Console.WriteLine($"\nSommelier: {respuesta}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError: {ex.Message}");
    }
}

Console.WriteLine("¡Salud! 🍻");
