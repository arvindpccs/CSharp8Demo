
using System;

namespace CSharp8Demos
{
    public readonly struct Point
    {
        public int X { get; }
        public int Y { get; }
        public Point(int x, int y) => (X, Y) = (x, y);
        public double Length => Math.Sqrt(X * X + Y * Y);
        public override string ToString() => $"({X},{Y})";
    }

    public static class ReadonlyMembersStructDemo
    {
        public static void Run()
        {
            Console.WriteLine("Readonly Members in Structs demo");
            var p = new Point(3, 4);
            Console.WriteLine(p.Length); // 5
            Console.WriteLine(p);        // (3,4)
        }
    }
}
