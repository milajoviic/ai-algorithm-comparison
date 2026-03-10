using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegaScout
{
    internal class Program
    {
        static int NegaScout(int depth, int[] values, int nodeIndex, int alpha, int beta)
        {
            if (depth == 2)
                return values[nodeIndex];
            int a = alpha;
            int b = beta;
            int score = -10000;

            for(int i=0;i<2;i++)
            {
                int childIndex = nodeIndex * 2 + i;
                int val=0;
                if(i == 0)
                {
                    val = -NegaScout(depth + 1, values, childIndex, -b, -a);
                }
                else
                {
                    val = -NegaScout(depth + 1, values, childIndex, -a - 1, -a);
                    if(i!=0 && val>a && val<b)
                    {
                        a = -NegaScout(depth + 1, values, childIndex, -b, -val);
                    }
                }
                
                score = Math.Max(score, val);
                a = Math.Max(a, score);


                if (alpha >= b) break;
            }

            return a;
        }
        static void Main(string[] args)
        {
            int[] values = { 3, 5, 6, 9 };

            Console.WriteLine("najbolja vrednost je:\t" + NegaScout(0, values, 0, int.MinValue, int.MaxValue));
        }
    }
}
