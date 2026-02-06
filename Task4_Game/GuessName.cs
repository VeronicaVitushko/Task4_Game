using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4_Game
{
    public class GuessName
    {

        private int secretNumber;
        private int attempts;

        public event Action<int, string> OnGuessMade;

        public GuessName()
        {
            attempts = 0;
            var rnd = new Random();
            secretNumber = rnd.Next(1, 101); 
        }

        public void StartGame()
        {
            Console.WriteLine("Игра началась! Угадайте число от 1 до 100.");

            while (true)
            {
                Console.Write("Ваш вариант: ");
                int guess = int.Parse(Console.ReadLine());

                string result = CheckGuess(guess);

                // вызываем событие
                OnGuessMade?.Invoke(guess, result);

                Console.WriteLine(result);

                if (result == "Верно!")
                    break;
            }
        }

        public string CheckGuess(int guess)
        {
            attempts++;

            if (guess < secretNumber)
                return "Загаданное число БОЛЬШЕ";
            else if (guess > secretNumber)
                return "Загаданное число МЕНЬШЕ";
            else
                return "Верно!";
        }

    }
}
