
using System;

namespace CSharp8Demos
{
    public static class SwitchExpressionsDemo
    {
        public static void Run()
        {
            Console.WriteLine("Switch Expressions demo");
            Console.WriteLine(Describe(2));   // "Two"
            Console.WriteLine(Describe(9));   // "Some"
            Console.WriteLine(Describe(99));  // "Many"
        }

        private static string Describe(int n) => n switch
        {
            1 => "One",
            2 => "Two",
            3 => "Three",
            >= 4 and <= 10 => "Some",
            _ => "Many"
        };
    }
}
