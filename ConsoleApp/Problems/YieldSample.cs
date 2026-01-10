using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Problems
{
    public class YieldSample
    {
        public static void Execute()
        {
            var numbers = GetNumbers();

            foreach (var item in numbers)
            {
                Console.WriteLine(item);
            }
        }

        private static IEnumerable<int> GetNumbers()
        {
            var random = Enumerable.Range(1, 10);
            foreach (var number in random)
            {
                yield return number;
            }
        }
    }
}
