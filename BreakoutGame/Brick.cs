using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreakoutGame
{
    internal class Brick : Sprite
    {
        enum BrickType
        {
            Standard,
            Durable,
            PowerUp
        }
        public Brick(BrickType type, Point position, Size size, Graphics graphics)
            : base(position, size, color, graphics) { }
        {
            draw(graphics);
        }
        public override void draw(Graphics graphics)
        {
            graphics.FillRectangle(new SolidBrush(Color), Position.X, Position.Y, Size.Width, Size.Height);

        }
        private void onCollision()
        {
            destroy();
        }
        private void destroy()
        {
            SpriteController.despawn(this);
        }
    }
}
