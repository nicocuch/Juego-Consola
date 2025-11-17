using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videojuego
{
    public class EnoughStaminaHandler : Handler
    {
        public override void Handle(Request req)
        {
            if (req.Stamina < 20)
            {
                Console.WriteLine("Fallo: No tenés suficiente stamina.");
                return;
            }

            next?.Handle(req);
        }
    }
}
