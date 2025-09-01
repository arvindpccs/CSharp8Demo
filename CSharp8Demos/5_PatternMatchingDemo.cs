
using System;

namespace CSharp8Demos
{
    public class Address
    {
        public string City { get; }
        public string Country { get; }
        public Address(string city, string country) { City = city; Country = country; }
        public void Deconstruct(out string city, out string country) { city = City; country = Country; }
    }

    public class Person
    {
        public string Name { get; }
        public int Age { get; }
        public Address Address { get; }
        public Person(string name, int age, Address address) => (Name, Age, Address) = (name, age, address);
        public void Deconstruct(out string name, out int age) { name = Name; age = Age; }
    }

    public static class PatternMatchingDemo
    {
        public static void Run()
        {
            Console.WriteLine("Pattern Matching demo");
            var p = new Person("Arvind", 35, new Address("Pune", "IN"));
            Console.WriteLine(Check(p));      // "Adult in Pune"
            Console.WriteLine(CheckCity(("Pune", "IN"))); // "Indian Pune"
        }

        private static string Check(Person person) => person switch
        {
            var (_, age) when age < 18 => "Minor",
            { Age: >= 18, Address: { City: "Pune" } } => "Adult in Pune",
            _ => "Other"
        };

        private static string CheckCity((string city, string country) t) => t switch
        {
            ("Pune", "IN") => "Indian Pune",
            (_, "IN") => "Somewhere in India",
            _ => "Somewhere else"
        };
    }
}
