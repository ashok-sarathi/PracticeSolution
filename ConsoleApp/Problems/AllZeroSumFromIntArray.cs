using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Problems
{
    public class AllZeroSumFromIntArray
    {
        public static void Execute()
        {
            var arr = new List<int> { 1, 2, 4, 3, 5, -2, 6, -3, -4 };

            for (int i = 0; i < arr.Count; i++)
            {
                for (int j = 0; j < arr.Count; j++)
                {
                    for (int k = 0; k < arr.Count; k++)
                    {
                        if ((i != j) && (j != k) && arr[i] + arr[j] + arr[k] == 0)
                        {
                            Console.WriteLine($"Triplet with zero sum: {arr[i]}, {arr[j]}, {arr[k]}");
                        }
                    }
                }
            }
        }
    }
}
