using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Auto miAuto = new Auto("Suran");
            Moto miMoto = new Moto("Yamaha");

            Console.WriteLine("Se creó el auto: " +miAuto.MostrarMarca());
            Console.WriteLine("Se creó la moto: "+miMoto.MostrarMarca());
            Console.WriteLine("Vamos a probar los vehículos");

            miAuto.Encender();
            miMoto.Encender();
            Console.WriteLine("Ambos funcionan");
            Console.Write("Vamos a apagar los vehículos\n");
            miAuto.Apagar();
            miMoto.Apagar();
        }
    }
}
