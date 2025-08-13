using System.Globalization;

namespace Exercicio11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double totalCompra = 0.0;
            char continuarComprando = 's';

            Console.WriteLine("--- Carrinho de Compras ---");

            while (continuarComprando == 's')
            {
                Console.WriteLine("Digite o valor do produto");
                totalCompra = totalCompra + Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

                Console.WriteLine("Deseja adicionar mais um produto? (s/n)");
                continuarComprando = Convert.ToChar(Console.ReadKey().toLower());
            }
             
            Console.WriteLine($"Total da Compra: R$ {totalCompra:F2}", CultureInfo.InvariantCulture);
        }
    }
}
