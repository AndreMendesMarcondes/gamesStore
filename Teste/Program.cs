using GS.Domain.Domain;

namespace Teste
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            Console.WriteLine("Meu id é: " + game.Id.ToString());

        }
    }
}
