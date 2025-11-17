using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videojuego
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string opc = "";
            Console.WriteLine("Elija qué personaje crear: Mage, Archer o Warrior");
            opc = Console.ReadLine();
            do
            {
                if (opc != "Mage" && opc != "Warrior" && opc != "Archer")
                {
                    Console.WriteLine("Opción inválida, vuelva a ingresar");
                    opc = Console.ReadLine();
                }
            } while (opc != "Mage" && opc != "Warrior" && opc != "Archer");
            Character pj;

            if (opc == "Mage")
            {
                pj = new MageCreator();
            }
            else if (opc == "Warrior")
            {
                pj = new WarriorCreator();
            }
            else
            {
                pj = new ArcherCreator();
            }
            pj.CreateCharacter();


            var h1 = new HasWeaponHandler();
            var h2 = new EnoughStaminaHandler();
            var h3 = new TargetInRangeHandler();

            h1.SetNext(h2).SetNext(h3);

            // Ejemplo de request
            var req = new Request
            {
                HasWeapon = true,
                Stamina = 100,
                TargetDistance = 5,
                WeaponRange = 10
            };

            h1.Handle(req);

        }
       
    }
}
