using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BebidaEjemplo
{
    class Tea : HotBeverage
    {
        protected override void AddMainIngredient()
        {
            Console.WriteLine("Agregando saquito de té...");
        }

        
        protected override void AddUserExtras()
        {
            Console.Write("¿Desea agregar limón al té? (s/n): ");
            string? respuesta = Console.ReadLine()?.ToLower();

            if (respuesta == "s")
            {
                Console.WriteLine("Agregando unas gotas de limón...");
            }
            else
            {
                Console.WriteLine("Sin limón.");
            }
        }

        protected override void AddExtras()
        {
            Console.WriteLine("Agregando miel.");
        }
    }
}
