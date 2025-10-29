using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreakoutGame
{
    internal class Paddle : Sprite
    {
        public Paddle(Point position, int size, Color color, Graphics graphics)
            : base(position, size, color, graphics)
        {
            draw();
        }

        public override void draw()
        {
            graphics.FillRectangle(new SolidBrush(Color), Position.X, Position.Y, Size, Size / 4);
        }
        public void reset()
        {
            // Logic to reset the paddle's position
        }
        public void move()
        {
            // Logic to move the paddle
        }

    }
}
