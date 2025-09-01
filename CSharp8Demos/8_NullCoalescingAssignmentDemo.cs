
using System;
using System.Collections.Generic;

namespace CSharp8Demos
{
    public static class NullCoalescingAssignmentDemo
    {
        public static void Run()
        {
            Console.WriteLine("Null-Coalescing Assignment demo");
            List<int>? list = null;
            list ??= new List<int>();
            list.Add(1);
            Console.WriteLine(list.Count); // 1

            string? name = null;
            name ??= "Unknown";
            Console.WriteLine(name);
        }
    }
}
