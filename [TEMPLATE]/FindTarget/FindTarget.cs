using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem
{
    public struct Location
    {
        int x, y;

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        public int X
        {
            get { return x; }
            set { x = value; }
        }
    }
    public static class FindTarget
    {
        #region YOUR CODE IS HERE
        //Your Code is Here:
        //==================
        /// <summary>
        /// Given the dimention of the board and the current location of the player, calculate the min number of moves to reach the given target or return -1 if can't be reached
        /// </summary>
        /// <param name="N">board dimension</param>
        /// <param name="src">current location of the player</param>
        /// <param name="target">target location</param>
        /// <returns>min number of moves to reach the target OR -1 if can't reach the target</returns>
        public static int Play(int N, Location src, Location target)
        {
            //REMOVE THIS LINE BEFORE START CODING
            throw new NotImplementedException();

        }

        public static int myTarget(int N, Location src, Location target)
        {
            int size = N * N;
            Vertix[] Node = new Vertix[size+1];


            return -1;
        }

        public static int initNodes(int N, Vertix[] Node)
        {
            for(int i =1; i<=N*N; i++)
            {
                Node[i] = new Vertix();
                int x = ((i - 1) / N) + 1;
                int y = ((i - 1) % N) + 1;
                Node[i].myPositoin = new Location { X = x, Y = y };
                int firstMoveRight = 2 + x;
                int firstMoveup = y - 3;

                int secondMoveRight = 2 + x;
                int secondMovedown = y + 3;

                int thirdMoveLeft = x - 2;
                int thirdMoveUp = y - 3;

                int fourthMoveLeft = x - 2;
                int fourthMoveDown = y + 3;

            }
            return 0;
        }
        #endregion
    }
    public class Vertix
    {
        public Location myPositoin;     
        public string color;
        public Location? parent;  
        public int dest;     
        public List<Location> adjc = new List<Location>();

        public Vertix()
        {
            this.color = "White";
            this.parent = null;
            this.dest = -1;
        }
    }
}
