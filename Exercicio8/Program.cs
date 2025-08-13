using System.Xml;

namespace Exercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota = 9.5;

            if (nota >= 9.0)
            {
                Console.WriteLine("A");
            }
            else if (nota >= 8.0 && nota < 9.0)
            {
                Console.WriteLine("B");
            }
            else if (nota >= 7.0 && nota < 8.0)
            {
                Console.WriteLine("C");
            }
            else if (nota >= 6.0 && nota < 7.0)
            {
                Console.WriteLine("D");
            }
            else
            {
                Console.WriteLine("E");
            }
        }
    }
}
