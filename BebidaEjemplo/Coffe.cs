using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BebidaEjemplo
{
    class Coffee : HotBeverage
    {
        protected override void AddMainIngredient()
        {
            Console.WriteLine("Agregando café molido...");
        }

        
        protected override void AddUserExtras()
        {
            Console.Write("¿Desea agregar azúcar al café? (s/n): ");
            string? respuesta = Console.ReadLine()?.ToLower();

            if (respuesta == "s")
            {
                Console.WriteLine("Agregando azúcar...");
            }
            else
            {
                Console.WriteLine("Sin azúcar.");
            }
        }
        protected override void AddExtras()
        {
            Console.WriteLine("Agregando un poco de espuma.");
        }
    }
}
