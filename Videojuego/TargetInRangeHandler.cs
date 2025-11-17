using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videojuego
{
    public class TargetInRangeHandler : Handler
    {
        public override void Handle(Request req)
        {
            if (req.TargetDistance > req.WeaponRange)
            {
                Console.WriteLine("Fallo: El objetivo está fuera de rango.");
                return;
            }

            Console.WriteLine("Ataque realizado con éxito!");
        }
    }
}
