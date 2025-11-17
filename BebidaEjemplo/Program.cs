using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BebidaEjemplo
{
    class Program
    {
        static void Main()
        {
            string? opcion;
            do
            {
                Console.WriteLine("¿Qué bebida desea preparar?");
                Console.WriteLine("1) Té");
                Console.WriteLine("2) Café");
                Console.Write("Seleccione una opción: ");

                opcion = Console.ReadLine();

                if (opcion != "1" && opcion != "2")
                {
                    Console.WriteLine("Opción inválida. Intentelo de nuevo.\n");
                }
            } while (opcion != "1" && opcion != "2");
            HotBeverage bebida;

                if (opcion == "1")
                {
                    bebida = new Tea();
                }
                else if (opcion == "2")
                {
                    bebida = new Coffee();
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                    return;
                }
            
            Console.WriteLine("\nPreparando su bebida...\n");
            bebida.Prepare();

            Console.WriteLine("\n¡Bebida lista!");
        }
    }
}
