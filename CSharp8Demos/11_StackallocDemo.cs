
using System;

namespace CSharp8Demos
{
    public static class StackallocDemo
    {
        public static void Run()
        {
            Console.WriteLine("Stackalloc demo");
            Span<int> numbers = stackalloc[] { 1, 2, 3, 4 };
            Console.WriteLine(numbers.Length); // 4
        }
    }
}
