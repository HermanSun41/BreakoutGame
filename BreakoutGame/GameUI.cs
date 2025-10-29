using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Graphics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;
using System.Drawing;

namespace BreakoutGame
{
    public partial class GameUI : Form
    {
        private Graphics background;
        public delegate void keyEventHandler(object sender, KeyEventArgs e);

        public GameUI()
        {
            InitializeComponent();

            background = CreateGraphics();

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            GameConditions = new GameConditions();
            SpriteController = new SpriteController();
            timer.Interval = 16; // Approximately 60 FPS
            timer.Tick += new EventHandler(timer1_Tick);
            
        }

        public void Paint(object sender, PaintEventArgs e)
        {
            for 
        }
     
        private void timer1_Tick(object sender, EventArgs e)
        {
            moveDrawing();
            Invalidate(); // Triggers the Paint event

        }

        public void handleMouseInput()
        {
            // Logi
        }


        private void GameUI_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void GameUI_KeyUp(object sender, KeyEventArgs e)
        {

        }
    }
}
