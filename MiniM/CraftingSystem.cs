using MinecraftConsole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniM
{
    class CraftingSystem
    {
        // Receta simple: 3 Piedras ("P") → 1 Pico ("PICO")
        public bool CraftPickaxe(Player player)
        {
            int cantidadPiedra;

            // Verificar si tiene piedras
            if (!player.HasItem("P", out cantidadPiedra))
            {
                Console.WriteLine("No tenés piedra para construir.");
                return false;
            }

            if (cantidadPiedra < 3)
            {
                Console.WriteLine("Necesitás 3 P de piedra. Tenés: " + cantidadPiedra);
                return false;
            }

            // Gastar materiales
            player.RemoveFromInventory("P", 3);

            // Agregar el objeto creado
            player.AddToInventory("PICO");

            Console.WriteLine("Construiste: PICO (requiere 3 P)");
            return true;
        }

    }

}
