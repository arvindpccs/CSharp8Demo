
using System;

namespace CSharp8Demos
{
    public static class NullableDemo
    {
        public static void Run()
        {
            Console.WriteLine("Nullable Reference Types demo");

#nullable enable
            string name = "Arvind";   // non-nullable
            string? nick = null;      // nullable

            Console.WriteLine($"Name length: {name.Length}");
            // Console.WriteLine(nick.Length); // would warn: possible null dereference

            nick ??= "NoNick";        // assign only if null
            Console.WriteLine($"Nick length: {nick.Length}");
#nullable restore
        }
    }
}
