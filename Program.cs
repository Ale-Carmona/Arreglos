using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();

            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        acciones.Agregar();
                        break;
                    case 2:
                        acciones.Mostrar();
                        break;
                }
            }
        }

        static int Menu()
        {
            Console.WriteLine("1)Agregar");
            Console.WriteLine("2)Mostrar");
            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;
        }


    }
}
