using GuessTheNumber.Models;

namespace GuessTheNumber.Services
{
    public class Game
    {
        private INumberGenerator generator;
        private GameSettings settings;
        private int secretNumber;
        private int attempts;
        private bool isFinished;

        private GuessValidator validator = new GuessValidator();
        private GuessAnalyzer analyzer = new GuessAnalyzer();

        public event Action<string> OnMessage;
        public event Action<GameResult> OnGameEnded;

        public bool IsFinished
        {
            get { return isFinished; }
        }

        public int AttemptsLeft
        {
            get { return settings.Difficulty.MaxAttempts - attempts; }
        }

        public GuessValidator GuessValidator
        {
            get => default;
            set
            {
            }
        }

        public GuessAnalyzer GuessAnalyzer
        {
            get => default;
            set
            {
            }
        }

        public INumberGenerator INumberGenerator
        {
            get => default;
            set
            {
            }
        }

        public GameSettings GameSettings
        {
            get => default;
            set
            {
            }
        }

        public GameResult GameResult
        {
            get => default;
            set
            {
            }
        }

        public Game(INumberGenerator generator)
        {
            this.generator = generator;
        }

        public void Start(GameSettings settings)
        {
            this.settings = settings;
            secretNumber = generator.Generate(settings.Difficulty.Min, settings.Difficulty.Max);
            attempts = 0;
            isFinished = false;

            if (OnMessage != null)
                OnMessage("Я загадал число от " + settings.Difficulty.Min + " до " + settings.Difficulty.Max + ". Удачи!");
        }

        public void MakeGuess(int guess)
        {
            if (validator.IsGameAlreadyFinished(isFinished))
            {
                if (OnMessage != null)
                    OnMessage("Игра уже закончена!");
                return;
            }
            if (validator.IsGuessInRange(guess, settings.Difficulty) == false)
            {
                if (OnMessage != null)
                    OnMessage("Число должно быть от " + settings.Difficulty.Min + " до " + settings.Difficulty.Max);
                return;
            }

            attempts++;
            string result = analyzer.Analyze(guess, secretNumber, attempts, settings.Difficulty.MaxAttempts);

            if (result == "win")
            {
                isFinished = true;
                if (OnMessage != null)
                    OnMessage("Правильно! Число было " + secretNumber + ". Ты угадал за " + attempts + " попыток!");

                GameResult gameResult = new GameResult(settings.PlayerName, settings.Difficulty.Name, secretNumber, attempts, true);
                if (OnGameEnded != null)
                    OnGameEnded(gameResult);
            }
            else if (result == "lose")
            {
                isFinished = true;
                if (OnMessage != null)
                    OnMessage("Попытки закончились. Я загадал " + secretNumber);

                GameResult gameResult = new GameResult(settings.PlayerName, settings.Difficulty.Name, secretNumber, attempts, false);
                if (OnGameEnded != null)
                    OnGameEnded(gameResult);
            }
            else if (result == "higher")
            {
                if (OnMessage != null)
                    OnMessage("Моё число БОЛЬШЕ. Осталось попыток: " + AttemptsLeft);
            }
            else 
            {
                if (OnMessage != null)
                    OnMessage("Моё число МЕНЬШЕ. Осталось попыток: " + AttemptsLeft);
            }
        }
    }
}