using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JPSB_9;

namespace Sem_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculadora C = new Calculadora();
            Class1 XD = new Class1();
            Console.WriteLine("Ingrese el número 1: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el número 2: ");
            int num2 = int.Parse(Console.ReadLine());
            int resultado = 0;
            C.sumar(num1,num2);
            C.restar(num1,num2);
            C.multiplicar(num1, num2);
            C.dividir(num1, num2);
        }
    }
}
