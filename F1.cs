using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    internal class F1
    {

        public F1() { }
        public F1(string nombre, string escuderia, int salario, int añosF1)
        {
            Nombre = nombre;
            Escuderia = escuderia;
            Salario = salario;
            AñosF1 = añosF1;
        }

        public string Nombre { get; set; }
        public string Escuderia { get; set; }
        public int Salario { get; set; }
        public int AñosF1 { get; set; }
    }
}
