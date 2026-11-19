using GuessTheNumber.Models;

namespace GuessTheNumber.Services
{
    public class GuessAnalyzer
    {
        public string Analyze(int guess, int secretNumber, int attempts, int maxAttempts)
        {
            if (guess == secretNumber)
            {
                return "win";
            }

            if (attempts >= maxAttempts)
            {
                return "lose";
            }

            if (guess < secretNumber)
            {
                return "higher";
            }

            return "lower";
        }
    }
}