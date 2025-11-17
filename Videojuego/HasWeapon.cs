using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videojuego
{
    public class HasWeaponHandler : Handler
    {
        public override void Handle(Request req)
        {
            if (!req.HasWeapon)
            {
                Console.WriteLine("Fallo: No tenés un arma equipada.");
                return;
            }

            next?.Handle(req);
        }
    }
}
