using System;

class Program
{
    // Búsqueda recursiva en arreglo
    static bool BuscarRevista(string[] catalogo, string titulo, int indice = 0)
    {
        if (indice >= catalogo.Length) return false; // No encontrado
        if (catalogo[indice].Equals(titulo, StringComparison.OrdinalIgnoreCase))
            return true; // Encontrado
        return BuscarRevista(catalogo, titulo, indice + 1); // Recursión
    }

    static void Main(string[] args)
    {
        string[] catalogo = {
            "National Geographic",
            "Scientific American",
            "Time",
            "Forbes",
            "Vogue",
            "PC World",
            "Sports Illustrated",
            "Science",
            "The Economist",
            "Reader's Digest"
        };

        int opcion;
        do
        {
            Console.WriteLine("\n===== CATALOGO DE REVISTAS =====");
            Console.WriteLine("1. Buscar revista");
            Console.WriteLine("2. Mostrar catalogo");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opcion: ");

            // Leer opción
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opcion invalida, intente nuevamente.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el titulo a buscar: ");
                    string titulo = Console.ReadLine();
                    if (BuscarRevista(catalogo, titulo))
                        Console.WriteLine("Resultado: Encontrado");
                    else
                        Console.WriteLine("Resultado: No encontrado");
                    break; // ✅ muy importante

                case 2:
                    Console.WriteLine("\n--- Catalogo de Revistas ---");
                    foreach (var revista in catalogo)
                        Console.WriteLine("- " + revista);
                    break; // ✅ muy importante

                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break; // ✅ muy importante

                default:
                    Console.WriteLine("Opcion invalida, intente nuevamente.");
                    break; // ✅ muy importante
            }

        } while (opcion != 3);
    }
}
