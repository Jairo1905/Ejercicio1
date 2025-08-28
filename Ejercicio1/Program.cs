using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            int a, b, c, p;
            Console.WriteLine("Ingrese el primer numero");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el tercer numero");
            c = int.Parse(Console.ReadLine());
            p = (a + b + c) / 3;
            Console.WriteLine("El promedio es " + p);
            if (p >= 12)
                Console.WriteLine("El alumno aprobo");
            else
                Console.WriteLine("El alumno desaprobo");
        }
    }
}