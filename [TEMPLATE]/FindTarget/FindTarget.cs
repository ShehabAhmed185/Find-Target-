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
            // throw new NotImplementedException();
            if (src.X == target.X && src.Y == target.Y)
                return 0;
            return myTarget( N,  src,  target);
        }

        public static int myTarget(int N, Location src, Location target)
        {
            int size = N * N +1;
            int[] isVisited = new int[size];
            Queue<Location> queue = new Queue<Location>();
            List<Location> adjc = new List<Location>();

            initGrids(isVisited);
            int index = GetIndex(src.X, src.Y, N);
            isVisited[index] = 0;
            queue.Enqueue(src);
            Location uPosition;
            int uIndex;
            while (queue.Count > 0)
            {
                uPosition = queue.Dequeue();
                uIndex = GetIndex(uPosition.X, uPosition.Y, N);
                if (uPosition.X == target.X && uPosition.Y == target.Y)
                    return isVisited[uIndex];
                adjc = GetAdjacents(uPosition, N);
                for(int i = 0; i<adjc.Count; i++)
                {
                    int adjIndex = GetIndex(adjc[i].X,adjc[i].Y,N);
                    if(isVisited[adjIndex] == -1)
                    {
                        queue.Enqueue(adjc[i]);
                        isVisited[adjIndex] = isVisited[uIndex] + 1;
                    }

                }

            }



            return -1;
        }
        public static void initGrids(int[] isVisited)
        {
            for(int i =0;i<isVisited.Length; i++)
            {
                isVisited[i] = -1;
            }
        }
        public static List<Location> GetAdjacents(Location curr, int N)
        {
            List<Location> adjc = new List<Location>();

            int x = curr.X;
            int y = curr.Y;

            int firstMoveRight = x + 2;
            int firstMoveUp = y - 3;

            int secondMoveRight = x + 2;
            int secondMoveDown = y + 3;

            int thirdMoveLeft = x - 2;
            int thirdMoveUp = y - 3;

            int fourthMoveLeft = x - 2;
            int fourthMoveDown = y + 3;

            if (firstMoveRight <= N && firstMoveRight >= 1 && firstMoveUp <= N && firstMoveUp >= 1)
            {
                adjc.Add(new Location { X = firstMoveRight, Y = firstMoveUp });
            }
            if (secondMoveRight <= N && secondMoveRight >= 1 && secondMoveDown <= N && secondMoveDown >= 1)
            {
                adjc.Add(new Location { X = secondMoveRight, Y = secondMoveDown });
            }
            if (thirdMoveLeft <= N && thirdMoveLeft >= 1 && thirdMoveUp <= N && thirdMoveUp >= 1)
            {
                adjc.Add(new Location { X = thirdMoveLeft, Y = thirdMoveUp });
            }
            if (fourthMoveLeft <= N && fourthMoveLeft >= 1 && fourthMoveDown <= N && fourthMoveDown >= 1)
            {
                adjc.Add(new Location { X = fourthMoveLeft, Y = fourthMoveDown });
            }

            return adjc;
        }
        public static int GetIndex(int x, int y, int N)
        {
            return (x - 1) * N + y;
        }
        #endregion
    }
   
}
