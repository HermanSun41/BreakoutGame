using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace BreakoutGame
{
    internal class SpriteController
    {
        public EventHandler handleCollision;

        public SpriteController()
        {

            
        }

        //    public List<Sprite> sprites;
        }
        public void spawn(Sprite e, Point position)
        {
            e.Position = position;
            // Add sprite to the game
        }
        public void despawn(Sprite e)
        {
        }
        public void updateGame()
        {
 
        }
        public void handleCollision(Sprite other)
        {
            if (other == null) return;
            // collision handling placeholder
        }

        public void resetGame()
        {
   //         Bricks.respawnBricks();
   //         paddle.reset();             //reset paddle position
   //         ball.reset();
        }

    }
}
