using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Videojuego
{
    class MageCreator: Character
    {
         
        public override void ChooseName()
        {
            Console.Write("Ingrese el nombre de su personaje: ");
            Name = Console.ReadLine();
        }
        public override void SelectClass()
        {
            Console.Write("Clase seleccionada: Mage\n");
        }
        public override void AssignStats()
        {
            Console.WriteLine("Asignando estadísticas básicas de Mage...");
        }
        public override void SelectStartingWeapon()
        {
            Console.WriteLine("Seleccione con qué arma comenzar:");
            StartingWeapon = Console.ReadLine();
        }
        public override void AfterCreation()
        {
            Console.WriteLine("Personaje creado con éxito:");
            SelectClass();
            Console.WriteLine("Nombre: " + Name);
            Console.WriteLine("Arma principal: " + StartingWeapon);
            Console.WriteLine("Stats: +100 Magia ");
        }
    }
}

