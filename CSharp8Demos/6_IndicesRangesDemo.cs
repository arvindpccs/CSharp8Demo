
using System;

namespace CSharp8Demos
{
    public static class IndicesRangesDemo
    {
        public static void Run()
        {
            Console.WriteLine("Indices & Ranges demo");
            int[] arr = {1,2,3,4,5};
            Console.WriteLine(arr[^1]);     // 5 (last element)
            var mid = arr[1..4];            // {2,3,4}
            Console.WriteLine(string.Join(",", mid));

            string s = "abcdef";
            Console.WriteLine(s[^2]);       // 'e'
            Console.WriteLine(s[2..^1]);    // "cde"
        }
    }
}
