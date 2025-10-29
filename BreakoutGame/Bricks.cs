using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreakoutGame
{
    internal class Bricks 
    {
        Array[,] bricks = new Array[5, 10];
        

        public Bricks()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    bricks[i, j] = Array.CreateInstance(typeof(object), new int[] { 1 }, new int[] { 0 });
                }
            }
        }
        //comprehend 
      



      //how to position?

    }
}
