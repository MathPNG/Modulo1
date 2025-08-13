namespace Exercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nomeProfissional = "João Programador";
            string emailContato = "joao.prog@exemplo.com";
            int anoNascimento = 2007;
            bool estaDisponivel = true;
            int idade = DateTime.Now.Year - anoNascimento;

            Console.WriteLine("--- Cartão de Visitas Digital ---");
            Console.WriteLine();
            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine($"{(estaDisponivel ? "Disponível para Projetos!" : "Não disponível no momento.")}");
            Console.WriteLine();

            estaDisponivel = false;

            Console.WriteLine("--- Status Digital ---");
            Console.WriteLine();
            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine($"{(estaDisponivel ? "Disponível para Projetos!" : "Não disponível no momento.")}");

        }
    }
}
