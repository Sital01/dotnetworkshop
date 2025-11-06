using System;
using System.Collections.Generic;

namespace workshop
{
    // TASK 1
//    internal class Program
//    {
//        static void Main(string[] args)
//    {
//        // Declare and initialize variables
//        string userName = "Sital Acharya";
//        int luckyNumber = 9;

//        // Print using string interpolation
//        Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");
//    }
//}


    // TASK 2
    //class Circle
    //{
    //    public const double PI = 3.1416;

    //    public static double CalculateArea(double radius)
    //    {
    //        return PI * radius * radius;
    //    }

    //    public static double CalculatePerimeter(double radius)
    //    {
    //        return 2 * PI * radius;
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine("--- Task 2: Constants ---");

    //        double radius = 6.5;
    //        Console.WriteLine($"Area of circle: {Circle.CalculateArea(radius)}");
    //        Console.WriteLine($"Perimeter of circle: {Circle.CalculatePerimeter(radius)}");
    //    }
    //}


    // TASK 3
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine("--- Task 3: Data Types and Type Conversion ---");

    //        byte b = 15;
    //        short s = 250;
    //        int i = 1200;
    //        long l = 80000L;
    //        float f = 2.75f;
    //        double d = 10.56;
    //        decimal dec = 35.42m;
    //        char c = 'B';
    //        bool flag = true;

    //        string intToString = 55.ToString();
    //        double stringToDouble = Convert.ToDouble("4.21");

    //        Console.WriteLine($"byte: {b}");
    //        Console.WriteLine($"short: {s}");
    //        Console.WriteLine($"int: {i}");
    //        Console.WriteLine($"long: {l}");
    //        Console.WriteLine($"float: {f}");
    //        Console.WriteLine($"double: {d}");
    //        Console.WriteLine($"decimal: {dec}");
    //        Console.WriteLine($"char: {c}");
    //        Console.WriteLine($"bool: {flag}");
    //        Console.WriteLine($"int to string: {intToString}");
    //        Console.WriteLine($"string to double: {stringToDouble}");
    //    }
    //}


    // TASK 4
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        int[] favoriteNumbers = { 4, 11, 7, 19, 2 };

    //        Array.Sort(favoriteNumbers);
    //        Array.Reverse(favoriteNumbers);

    //        Console.WriteLine("Numbers in descending order:");
    //        for (int i = 0; i < favoriteNumbers.Length; i++)
    //        {
    //            Console.WriteLine(favoriteNumbers[i]);
    //        }

    //        int position = Array.IndexOf(favoriteNumbers, 11);
    //        if (position != -1)
    //        {
    //            Console.WriteLine($"The number 11 is at position {position} in the array.");
    //        }
    //        else
    //        {
    //            Console.WriteLine("The number 11 is not in the array.");
    //        }
    //    }
    //}


    // TASK 5
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine("--- Task 5: DateTime and TimeSpan ---");

    //        // Create DateTime variable for birthdate
    //        DateTime birthDate = new DateTime(2005, 1, 1);

    //        // Create DateTime variable for current date and time
    //        DateTime now = DateTime.Now;

    //        // Calculate age using TimeSpan
    //        TimeSpan ageSpan = now - birthDate;
    //        int age = (int)(ageSpan.TotalDays / 365.25);

    //        // Print birthdate, current date, and age
    //        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
    //        Console.WriteLine($"Current date: {now}");
    //        Console.WriteLine($"Age: {age} years");

    //        // Add 10 days to birthdate and print
    //        DateTime newDate = birthDate.AddDays(10);
    //        Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");
    //    }
    //}


    // TASK 6
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Console.WriteLine("--- Task 6: Generic Collections (List and Dictionary) ---");

    //        // Create a List of favorite fruits
    //        List<string> fruits = new List<string> { "Apple", "Kiwi", "Mango" };

    //        // Add a new fruit
    //        fruits.Add("Orange");

    //        // Remove one fruit
    //        fruits.Remove("Kiwi");

    //        // Print all fruits in the list
    //        Console.WriteLine("Fruits list:");
    //        foreach (var fruit in fruits)
    //            Console.WriteLine(fruit);

    //        // Create a Dictionary with fruit IDs
    //        Dictionary<int, string> fruitDict = new Dictionary<int, string>
    //        {
    //            { 1, "Apple" },
    //            { 2, "Mango" },
    //            { 3, "Orange" }
    //        };

    //        // Add a new entry
    //        fruitDict.Add(4, "Grapes");

    //        // Print all key-value pairs
    //        Console.WriteLine("\nFruit Dictionary:");
    //        foreach (var kvp in fruitDict)
    //            Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
    //    }
    //}
}
