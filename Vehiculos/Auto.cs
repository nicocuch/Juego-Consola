using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos
{
    public class Auto : Vehiculo, IConducible
    {
        public Auto(string marca) : base(marca) 
        { 

        }
        public void Encender()
        {
            Console.WriteLine("El auto está encendido");
        }
        public void Apagar()
        {
            Console.WriteLine("El auto está apagado");
        }
    }
}