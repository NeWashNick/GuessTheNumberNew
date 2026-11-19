using GuessTheNumber.Services;
using GuessTheNumber.UI;

namespace GuessTheNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            INumberGenerator generator = new RandomNumberGenerator();
            IStatisticsStorage storage = new FileStatisticsStorage();
            Game game = new Game(generator);
            ConsoleUI ui = new ConsoleUI(game, storage);
            ui.Run();
        }
    }
}