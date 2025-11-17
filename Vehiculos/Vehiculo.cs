using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos
{
    public class Vehiculo
    {
            private string marca;

            public Vehiculo(string marca)
            {
                this.marca = marca;
            }

            public string MostrarMarca()
            {
                return marca;
            }
        }
    }


