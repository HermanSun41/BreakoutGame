using System;
using System.Drawing;

namespace BreakoutGame
{
    internal class Ball : Sprite
    {
        private int speed;
        private int directionX;
        private int directionY;

        public Ball(Point position, int size, Color color, Graphics graphics, int speed, int directionX, int directionY)
            : base(position, size, color, graphics)
        {
            this.speed = speed;
            this.directionX = directionX;
            this.directionY = directionY;

            // Prefer to call draw from your form's Paint handler.
            // If you must draw here, call the override with the Graphics instance:
            // draw(this.Graphics);
        }

        // Must match the abstract signature from Sprite
        public override void draw(Graphics graphics)
        {
            if (graphics == null) return;

            // Use properties from Sprite: Position, Size, Color
            using (var brush = new SolidBrush(this.Color))
            {
                graphics.FillEllipse(brush, this.Position.X, this.Position.Y, this.Size, this.Size);
            }
        }

        public void move()
        {
            // Point is a struct — assign a new Point object
            var newX = this.Position.X + directionX * speed;
            var newY = this.Position.Y + directionY * speed;
            this.Position = new Point(newX, newY);
        }

        private void Bounce()
        {
            // Example simple bounce off left/right/top walls (adjust to your viewport)
            // Assume you have access to some bounds (e.g., form width/height)
            // if (Position.X <= 0 || Position.X + Size >= playAreaWidth) directionX = -directionX;
            // if (Position.Y <= 0) directionY = -directionY;
        }

        public void resetPosition(Point start)
        {
            this.Position = start;
            // optionally reset directions/speed
        }
    }
}
