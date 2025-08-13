namespace Exercicio15
{
    internal class Program
    {
        public static bool VerificarPrecoPromocional(double precoProduto, double precoMaximo)
        {
            return precoProduto <= precoMaximo;
        }

        static void Main(string[] args)
        {
            double precoMaximo = 50.0;

            double preco1 = 45.0;
            Console.WriteLine($"Verificando produto 1 (R$ {preco1} com máximo R$ {precoMaximo}):");
            if (VerificarPrecoPromocional(preco1, precoMaximo))
            {
                Console.WriteLine("Está em promoção!");
            }
            else
            {
                Console.WriteLine("Não está em promoção.");
            }

            Console.WriteLine();

            double preco2 = 55.0;
            Console.WriteLine($"Verificando produto 2 (R$ {preco2} com máximo R$ {precoMaximo}):");
            if (VerificarPrecoPromocional(preco2, precoMaximo))
            {
                Console.WriteLine("Está em promoção!");
            }
            else
            {
                Console.WriteLine("Não está em promoção.");
            }
        }
    }
}
