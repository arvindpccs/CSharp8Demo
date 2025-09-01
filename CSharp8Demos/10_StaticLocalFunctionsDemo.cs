
using System;

namespace CSharp8Demos
{
    public static class StaticLocalFunctionsDemo
    {
        public static void Run()
        {
            Console.WriteLine("Static Local Functions demo (Fibonacci)");
            Console.WriteLine(Fib(10)); // 55
        }

        private static int Fib(int n)
        {
            return Compute(n);

            static int Compute(int k) => k <= 1 ? k : Compute(k - 1) + Compute(k - 2);
        }
    }
}
