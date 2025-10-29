using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreakoutGame
{
    internal class GameConditions
    {
        public int score;
        public enum state
        {
            Start,
                Playing,
            Paused,
            GameOver
        }
        public EventHandler win;
        public EventHandler lose;

        public GameConditions()
        {
            score = 0;
        }
        public void resetGame()
        {
            score = 0;

        }
        public void updateScore(int points)
        {
            score += points;
        }
        public void StartGame()
        {
            // Logic to start the game
        }
        public void StopGame()
        {
        }



    }
}
