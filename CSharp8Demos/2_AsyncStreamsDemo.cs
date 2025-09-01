
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CSharp8Demos
{
    public static class AsyncStreamsDemo
    {
        public static async Task Run()
        {
            Console.WriteLine("Async Streams demo");
            await foreach (var n in CountAsync(5))
            {
                Console.Write($"{n} ");
            }
            Console.WriteLine();
        }

        private static async IAsyncEnumerable<int> CountAsync(int max)
        {
            for (int i = 1; i <= max; i++)
            {
                await Task.Delay(150); // simulate async work
                yield return i;
            }
        }
    }
}
