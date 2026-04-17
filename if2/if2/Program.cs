using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;

            Console.Write("Informe 1º valor: ");
            a = int.Parse(Console.ReadLine());
            Console.Write("Informe 2º valor: ");
            b = int.Parse(Console.ReadLine());

            if (a == b)
            {
                Console.WriteLine("Iguais");
            }
            else
            {
                if (a > b)
                {
                    Console.WriteLine("1º é maior");
                }
                else
                {
                    Console.WriteLine("2º é maior");
                }
            }
        }
    }
}
