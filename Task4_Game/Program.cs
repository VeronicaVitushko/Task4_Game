using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4_Game
{
    class Program
    {
        static void Main()
        {
            GuessName game = new GuessName();
            GameLogger logger = new GameLogger("gamelog.txt");

            game.OnGuessMade += logger.LogGuess;

            game.StartGame();

            Console.WriteLine("Игра завершена! Логи записаны в gamelog.txt");
        }
    }
}