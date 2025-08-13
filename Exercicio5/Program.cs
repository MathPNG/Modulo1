namespace Exercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int idadeParticipante = 17;
            bool temAutorizacao = true;
            bool jaJogouAntes = false;

            bool maiorOuIgual16 = true;
            bool exato17 = true;

            Console.WriteLine($"Idade: {idadeParticipante}");
            Console.WriteLine($"Tem autorização: {temAutorizacao}");
            Console.WriteLine($"Já jogou antes: {jaJogouAntes}");
            Console.WriteLine();
            Console.WriteLine($"Maior ou igual a 16 anos: {maiorOuIgual16}");
            Console.WriteLine($"Exato 17 anos: {exato17}");
            Console.WriteLine();

            bool podeJogar1 = (idadeParticipante >= 16 && temAutorizacao);
            bool podeJogar2 = (idadeParticipante >= 16 || jaJogouAntes);
            bool Autorizacao = !temAutorizacao;

            Console.WriteLine(podeJogar1 ? "Sim" : "Não");
            Console.WriteLine(podeJogar2 ? "Sim" : "Não");
            Console.WriteLine(Autorizacao ? "Sim" : "Não");
        }
    }
}
