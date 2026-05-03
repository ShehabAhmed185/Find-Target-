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
            int size = N * N;
            Vertix[] Node = new Vertix[size+1];
            initNodes(N,Node);
            int index = GetIndex(src.X, src.Y, N);
            Location root = Node[index].myPositoin;
            Node[index].color = 1;      // white = 0 ,,, gray = 1 ,,,,,,,, black = 2
            Node[index].dest = 0;
            Queue<Vertix> queue = new Queue<Vertix>();
            queue.Enqueue(Node[index]);
            while (queue.Count > 0)
            {
                Vertix u = queue.Dequeue();
                if (u.myPositoin.X == target.X && u.myPositoin.Y == target.Y)
                {
                    return u.dest;
                }
                int uIndex = GetIndex(u.myPositoin.X, u.myPositoin.Y, N);
                Node[uIndex].color = 2;
                for (int i = 0; i < u.adjc.Count; i++)
                {
                    Location adj = u.adjc[i];
                    int neighborIndex = GetIndex(adj.X, adj.Y, N);
                   if( Node[neighborIndex].color == 0)
                    {
                        Node[neighborIndex].color = 1;      // white = 0 ,,, gray = 1 ,,,,,,,, black = 2
                        Node[neighborIndex].parent = u.myPositoin;
                        Node[neighborIndex].dest = u.dest + 1;
                        queue.Enqueue(Node[neighborIndex]);
                    }
                   
                }
            }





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

                if(firstMoveRight <= N && firstMoveRight >=1 && firstMoveup <= N && firstMoveup >= 1)
                {
                    Node[i].adjc.Add(new Location { X = firstMoveRight, Y = firstMoveup });
                }
                if (secondMoveRight <= N && secondMoveRight >= 1 && secondMovedown <= N && secondMovedown >= 1)
                {
                    Node[i].adjc.Add(new Location { X = secondMoveRight, Y = secondMovedown });
                }
                if (thirdMoveLeft <= N && thirdMoveLeft >= 1 && thirdMoveUp <= N && thirdMoveUp >= 1)
                {
                    Node[i].adjc.Add(new Location { X = thirdMoveLeft, Y = thirdMoveUp });
                }
                if (fourthMoveLeft <= N && fourthMoveLeft >= 1 && fourthMoveDown <= N && fourthMoveDown >= 1)
                {
                    Node[i].adjc.Add(new Location { X = fourthMoveLeft, Y = fourthMoveDown });
                }
            }
            return 0;
        }
        public static int GetIndex(int x, int y, int N)
        {
            return (x - 1) * N + y;
        }
        #endregion
    }
    public class Vertix
    {
        public Location myPositoin;     
        public int color;
        public Location? parent;  
        public int dest;     
        public List<Location> adjc = new List<Location>();

        public Vertix()
        {
            this.color = 0; // white = 0 ,,, gray = 1 ,,,,,,,, black = 2
            this.parent = null;
            this.dest = -1;
        }
    }
}
