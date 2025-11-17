using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videojuego
{
    public abstract class Character
    {
        public string Name { get; protected set; } = "";
        public string StartingWeapon { get; protected set; } = "";
        public void CreateCharacter()
        {
            SelectClass();
            ChooseName();
            SelectStartingWeapon();
            AssignStats();
            AfterCreation();
        }
        public abstract void ChooseName();
        public abstract void SelectClass();
        public virtual void AssignStats()
        {
            Console.WriteLine("Asignando estadísticas básicas...");
        }
        public abstract void SelectStartingWeapon();
        public virtual void AfterCreation()
        {
            
        }


    }
}
