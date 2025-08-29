using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    internal class Acciones
    {
        F1 fff = new F1();
        F1 [] arreglosF1;


        public void Agregar()
        {
            Console.WriteLine("cuantos pilotos deseas arreglar?");
            int num = Convert.ToInt32(Console.ReadLine());
            arreglosF1 = new F1[num];

            for (int i = 0; i < arreglosF1.Length; i++)
            {
                Console.WriteLine("nombre:");
                fff.Nombre=Console.ReadLine();

                Console.WriteLine("Escuderia");
                fff.Escuderia=Console.ReadLine();

                Console.WriteLine("salario:");
                fff.Salario=Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("AñosF1");
                fff.AñosF1 = Convert.ToInt32(Console.ReadLine());

                arreglosF1 [i] = new F1(fff.Nombre, fff.Escuderia, fff.Salario, fff.AñosF1);
            }
        }

        public void Mostrar()
        {
            foreach (var formula in arreglosF1)
            {
                Console.WriteLine($"Nombre:{formula.Nombre}");
                Console.WriteLine($"Escuderia:{formula.Escuderia}");
                Console.WriteLine($"Salario:{formula.Salario}");
                Console.WriteLine($"Años: {formula.AñosF1}");
            
            }
        }

    }
}
