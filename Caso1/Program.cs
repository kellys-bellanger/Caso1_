using System;
using System.Collections.Generic;

class Program
{

    static void Main()
    {
        Stack<string> acciones = new Stack<string>();
        int opcion;

        do
        {
            MostrarMenu();
            opcion = LeerOpcion();

            switch (opcion)
            {
                case 1:
                    AgregarAccion(acciones);
                    break;
                case 2:
                    VerUltimaAccion(acciones);
                    break;
                case 3:
                    DeshacerUltimaAccion(acciones);
                    break;
                case 4:
                    MostrarHistorial(acciones);
break;
                case 5:
                    Console.WriteLine("Saliendo...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
            }

            if (opcion != 5)
            {
                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 5);
    }


    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Sistema de Control de Versiones (simulado) ===");
        Console.WriteLine("1) Agregar una nueva acción");
        Console.WriteLine("2) Ver la última acción");
        Console.WriteLine("3) Deshacer la última acción (Undo)");
        Console.WriteLine("4) Mostrar historial");
        Console.WriteLine("5) Salir");
        Console.Write("Elige una opción: ");
    }

    static int LeerOpcion()
    {
        if (int.TryParse(Console.ReadLine(), out int op))
            return op;
        return 0; 
    }


    static void AgregarAccion(Stack<string> acciones)
    {
        Console.Write("Escribe la acción (ej.: 'Agregar función'): ");
        string texto = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(texto))
        {
            Console.WriteLine("No puedes dejar la acción vacía.");
            return;
        }

        acciones.Push(texto.Trim());
        Console.WriteLine("Acción agregada.");
    }

 static void VerUltimaAccion(Stack<string> acciones)
    {
        if (acciones.Count == 0)
        {
            Console.WriteLine("No hay acciones registradas.");
            return;
        }

        Console.WriteLine($"Última acción: {acciones.Peek()}");
    }

    static void DeshacerUltimaAccion(Stack<string> acciones)
    {
        if (acciones.Count == 0)
        {
            Console.WriteLine("No hay acciones para deshacer.");
            return;
        }

        string deshecha = acciones.Pop();
        Console.WriteLine($"Se deshizo: {deshecha}");
    }
 static void MostrarHistorial(Stack<string> acciones)
    {
        if (acciones.Count == 0)
        {
            Console.WriteLine("No hay acciones en el historial.");
            return;
        }

        Console.WriteLine("Historial (de más reciente a más antigua):");
        foreach (var a in acciones)
            Console.WriteLine($"- {a}");
    }
}
