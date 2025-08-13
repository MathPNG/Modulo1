namespace Exercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota1 = 7.5;
            double nota2 = 8.0;
            double nota3 = 6.5;

            double media = (nota1 + nota2 + nota3) / 3;
            int frequencia = 75;

            bool aprovado1 = media >= 7 && frequencia >= 75;

            Console.WriteLine("Nota 1: " + nota1);
            Console.WriteLine("Nota 2: " + nota2);
            Console.WriteLine("Nota 3: " + nota3);
            Console.WriteLine("Frequência do Aluno: " + frequencia + "%");
            Console.WriteLine();
            Console.WriteLine($"Média do Aluno: {media:F2}");
            Console.WriteLine("Aprovado: " + (aprovado1 ? "Sim" : "Não"));
        }
    }
}
