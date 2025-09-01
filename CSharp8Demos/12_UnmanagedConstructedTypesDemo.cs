
using System;

namespace CSharp8Demos
{
    public struct Pair<T> where T : unmanaged
    {
        public T A;
        public T B;
    }

    public static class UnmanagedConstructedTypesDemo
    {
        public static void Run()
        {
            Console.WriteLine("Unmanaged Constructed Types demo");
            var p = new Pair<int> { A = 1, B = 2 }; // OK
            Console.WriteLine(p.A + p.B);
            // var bad = new Pair<string>(); // won't compile: string is not unmanaged
        }
    }
}
