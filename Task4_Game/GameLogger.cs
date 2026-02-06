using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4_Game
{
    internal class GameLogger
    {
        private string filePath;

        public GameLogger(string filePath)
        {
            this.filePath = filePath;
        }
        public void LogGuess(int guess, string result)
        {
            using (var writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine($"{DateTime.Now}: Введено {guess} -> {result}");
            }
        }
    }
}
