using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreakoutGame
{
    internal interface Movable : Sprite
    {        
        void Move(int deltaX, int deltaY);
        
    }
}
