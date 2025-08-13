namespace Exercicio14
{
    internal class Program
    {
        static void Main(string[] args)
        {
        double media = CalcularMedia(7.5, 8.0, 6.0);
            Console.WriteLine($"A média é: {media:F2}");
        }

        public static double CalcularMedia(double n1, double n2, double n3)
        {
            double soma = n1 + n2 + n3;
            double media = soma / 3;
            return media;
        }
    }
}
