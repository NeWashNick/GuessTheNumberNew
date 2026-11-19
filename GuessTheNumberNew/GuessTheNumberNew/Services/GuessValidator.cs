using GuessTheNumber.Models;

namespace GuessTheNumber.Services
{
    public class GuessValidator
    {
        public bool IsGameAlreadyFinished(bool isFinished)
        {
            return isFinished;
        }

        public bool IsGuessInRange(int guess, Difficulty difficulty)
        {
            if (guess < difficulty.Min || guess > difficulty.Max)
                return false;
            return true;
        }
    }
}