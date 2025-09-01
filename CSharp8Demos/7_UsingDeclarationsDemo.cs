
using System;
using System.IO;

namespace CSharp8Demos
{
    public static class UsingDeclarationsDemo
    {
        public static void Run()
        {
            Console.WriteLine("Using Declarations demo (writes out.txt)");
            using var writer = new StreamWriter("out.txt");
            writer.WriteLine("Hello C# 8 using declarations");
        }
    }
}
