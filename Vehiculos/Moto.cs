using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos
{
    public class Moto : Vehiculo, IConducible
    {
        public Moto(string marca) : base(marca)
        {

        }
        public void Encender()
        {
            Console.WriteLine("La moto está encendida");
        }
        public void Apagar()
        {
            Console.WriteLine("La moto está apagada");
        }
    }
}

