
using System;
using System.Threading.Tasks;

namespace CSharp8Demos
{
    class Program
    {
        static async Task Main()
        {

            while (true)
            {
                Console.WriteLine("=== C# 8 Demo Menu ===");
                Console.WriteLine(" 1) Nullable Reference Types");
                Console.WriteLine(" 2) Async Streams (IAsyncEnumerable<T>)");
                Console.WriteLine(" 3) Default Interface Members");
                Console.WriteLine(" 4) Switch Expressions");
                Console.WriteLine(" 5) Pattern Matching Enhancements");
                Console.WriteLine(" 6) Indices & Ranges (^ and ..)");
                Console.WriteLine(" 7) Using Declarations");
                Console.WriteLine(" 8) Null-Coalescing Assignment (??=)");
                Console.WriteLine(" 9) Readonly Members in Structs");
                Console.WriteLine("10) Static Local Functions");
                Console.WriteLine("11) Stackalloc in Nested Expressions");
                Console.WriteLine("12) Unmanaged Constructed Types");
                Console.WriteLine(" 0) Exit");
                Console.Write("Select: ");
                var input = Console.ReadLine();
                Console.WriteLine();

                if (input == "0" || string.IsNullOrWhiteSpace(input)) break;

                switch (input)
                {
                    case "1": NullableDemo.Run(); break;
                    case "2": await AsyncStreamsDemo.Run(); break;
                    case "3": DefaultInterfaceMembersDemo.Run(); break;
                    case "4": SwitchExpressionsDemo.Run(); break;
                    case "5": PatternMatchingDemo.Run(); break;
                    case "6": IndicesRangesDemo.Run(); break;
                    case "7": UsingDeclarationsDemo.Run(); break;
                    case "8": NullCoalescingAssignmentDemo.Run(); break;
                    case "9": ReadonlyMembersStructDemo.Run(); break;
                    case "10": StaticLocalFunctionsDemo.Run(); break;
                    case "11": StackallocDemo.Run(); break;
                    case "12": UnmanagedConstructedTypesDemo.Run(); break;
                    default: Console.WriteLine("Invalid choice."); break;
                }

                Console.WriteLine();
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}
