
using System;

namespace CSharp8Demos
{
    public interface ILogger
    {
        void Log(string message);

        // default implementation (new API without breaking implementers)
        void LogError(string error) => Log($"ERROR: {error}");
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message) => Console.WriteLine(message);
        // Inherit LogError or override if needed
    }

    public static class DefaultInterfaceMembersDemo
    {
        public static void Run()
        {
            Console.WriteLine("Default Interface Members demo");
            ILogger log = new ConsoleLogger();
            log.Log("Hello");
            log.LogError("Something went wrong");
        }
    }
}
