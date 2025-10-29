using System;
using System.Drawing;

namespace BreakoutGame
{
    internal abstract class Sprite
    {
        public Point Position { get; set; }
        public int Size { get; set; }
        public Color Color { get; set; }
        public Graphics Graphics { get; set; }

        private Brush brush;
        protected Brush Brush => brush;

        public Sprite(Point position, int size, Color color, Graphics graphics)
        {
            this.Position = position;
            this.Size = size;
            this.Color = color;
            this.Graphics = graphics;
            brush = new SolidBrush(color);
        }

        // Pass the drawing surface (Graphics) from the Paint event (e.Graphics).
        public abstract void draw(Graphics graphics);

        public abstract void reset();
        public abstract void onCollision(Sprite other);
   
    }
}
