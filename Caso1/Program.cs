using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ControlVersiones
{
    private Stack<string> acciones;

    //Declaracion de la pila
    public ControlVersiones()
    {    //inicializacion de la pila
        acciones = new Stack<string>();
    }

    public void RegistrarAccion(string descripcion)
    {
        acciones.Push(descripcion);
        Console.WriteLine($"\n Acción registrada (PUSH): '{descripcion}'");
    }

    public string DeshacerUltimaAccion()
    {
        if (acciones.Count > 0)
        {
            string accionDeshecha = acciones.Pop();
            return $"Acción deshecha (POP): '{accionDeshecha}'";
        }
        else
        {
            return "No hay acciones para deshacer.";
        }
    }

    public string VerUltimaAccion()
    {
        if (acciones.Count > 0)
            return $"Última acción registrada (PEEK): '{acciones.Peek()}'";
        else
            return "No hay acciones registradas.";
    }

    public void MostrarHistorial()
    {
        Console.WriteLine("\n--- Historial Actual de Acciones (Cima a Base) ---");
        if (acciones.Count == 0)
        {
            Console.WriteLine("El historial está vacío.");
            return;
        }

        foreach (var accion in acciones)
        {
            Console.WriteLine($"- {accion}");
        }
        Console.WriteLine("--------------------------------------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- CASO DE ESTUDIO 1: PILAS – CONTROL DE OPERACIONES ---\n");

        ControlVersiones sistema = new ControlVersiones();

        // 1. Registrar Acciones (PUSH)
        sistema.RegistrarAccion("Agregar función de Login");
        sistema.RegistrarAccion("Eliminar clase obsoleta 'LegacyCode'");
        sistema.RegistrarAccion("Modificar variable global 'MAX_SIZE'");

        // Visualizar el historial
        sistema.MostrarHistorial();

        // 2. Visualizar la última acción (PEEK)
        Console.WriteLine("\n" + sistema.VerUltimaAccion());

        // 3. Deshacer la última acción (POP)
        Console.WriteLine("\n" + sistema.DeshacerUltimaAccion());

        // Visualizar el nuevo estado
        sistema.MostrarHistorial();

        // 4. Intentar deshacer una acción más
        Console.WriteLine("\n" + sistema.DeshacerUltimaAccion());

        Console.WriteLine("\nPresiona cualquier tecla para finalizar...");
        Console.ReadKey();
    }
}