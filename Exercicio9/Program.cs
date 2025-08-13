namespace Exercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tipoTrajeto = '2';

            switch (tipoTrajeto) {
                case '1':
                    Console.WriteLine("Trajeto curto. Sugestão: Vá a pé ou de bicicleta");
                    break;
                case '2':
                    Console.WriteLine("Trajeto médio. Sugestão: Vá de carro ou transporte público");
                    break;
                case '3':
                    Console.WriteLine("Trajeto longo. Sugestão: Vá de avião ou ônibus de viagem");
                    break;
                default:
                    Console.WriteLine("Trajeto inválido. Por favor, escolha entre 1, 2 ou 3.");
                    break;
            }
        }
    }
}
