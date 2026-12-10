using System;
using System.Collections.Generic;

public class Hello
{
    static void Main()
    {
        Dictionary<int, string> e = new Dictionary<int, string>();

        e.Add(101, "Rahul");
        e.Add(102, "Nayan");
        e.Add(103, "Aditya");

        Console.WriteLine("Employee 101 : " + e[101]);

        Console.WriteLine("Count : " + e.Count);

        Console.WriteLine("Contains Key 102 : " + e.ContainsKey(102));

        Console.WriteLine("Contains Value Rahul : " + e.ContainsValue("Rahul"));

        e[102] = "Rohan";

        if (e.TryGetValue(103, out string name))
        {
            Console.WriteLine("Found : " + name);
        }

        Console.WriteLine("\nDictionary Data:");

        foreach (KeyValuePair<int, string> item in e)
        {
            Console.WriteLine(item.Key + " -> " + item.Value);
        }

        e.Remove(101);

        Console.WriteLine("\nAfter Remove:");

        foreach (var item in e)
        {
            Console.WriteLine(item.Key + " -> " + item.Value);
        }

        Console.WriteLine("\nKeys:");
        foreach (var key in e.Keys)
        {
            Console.WriteLine(key);
        }

        Console.WriteLine("\nValues:");
        foreach (var value in e.Values)
        {
            Console.WriteLine(value);
        }

        // Clear
        // e.Clear();

        Console.WriteLine("\nFinal Count : " + e.Count);
    }
}