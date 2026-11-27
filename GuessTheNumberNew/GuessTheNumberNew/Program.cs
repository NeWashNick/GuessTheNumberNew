using GuessTheNumber.Services;
using GuessTheNumber.UI;

namespace GuessTheNumber
{
    class Program
    {
        public ConsoleUI ConsoleUI
        {
            get => default;
            set
            {
            }
        }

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