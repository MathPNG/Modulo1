namespace Exercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int quantidadeSalgadinho = 10;
            double precoSalgadinho = 4.99;

            int quantidadeRefrigerante = 5;
            double precoRefrigerante = 7.49;

            double custoSalgadinho = quantidadeSalgadinho * precoSalgadinho;
            double custoRefrigerante = quantidadeRefrigerante * precoRefrigerante;
            double custoTotal = custoSalgadinho + custoRefrigerante;

            Console.WriteLine($"Custo total dos salgadinhos: R$ + {custoSalgadinho:F2}");
            Console.WriteLine($"Custo total dos refrigerantes: R$ + {custoRefrigerante:F2}");
            Console.WriteLine($"Custo total da compra: R$ + {custoTotal:F2}");

        }
    }
}
