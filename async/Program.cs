using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace async
{
    using System;
    using System.Threading.Tasks;

    class Program
    {
        static async Task Main()
        {
            // Llamamos a las dos "promesas" C#
            var r1 = await Tarea1();
            var r2 = await Tarea2();

            Console.WriteLine($"{r1}, {r2}");
        }

        // Esto es como promise1
        static async Task<string> Tarea1()
        {
            await Task.Delay(2000); // Simula algo que tarda 2 segundos
            return "Resultado de tarea 1";
        }

        // Esto es como promise2
        static async Task<string> Tarea2()
        {
            await Task.Delay(1000); // Simula algo que tarda 1 segundo
            return "Resultado de tarea 2";
        }
    }
}
