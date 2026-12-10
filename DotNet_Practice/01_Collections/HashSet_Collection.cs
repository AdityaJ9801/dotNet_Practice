using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> students = new HashSet<string>();

        HashSet<int> s1 = new HashSet<int>()
        {
            10, 20, 30
        };

        HashSet<int> s2 = new HashSet<int>()
        {
            30, 40, 50
        };

        // Add
        students.Add("Rahul");
        students.Add("Nayan");
        students.Add("Aditya");
        students.Add("Rahul"); // Duplicate ignored

        Console.WriteLine("Initial Data:");

        foreach (string s in students)
        {
            Console.WriteLine(s);
        }

        Console.WriteLine("\nCount: " + students.Count);

        // Contains
        Console.WriteLine("\nContains Rahul: "
                          + students.Contains("Rahul"));

        // Remove
        students.Remove("Nayan");

        Console.WriteLine("\nAfter Remove:");

        foreach (string s in students)
        {
            Console.WriteLine(s);
        }

        // Display s1
        Console.WriteLine("\ns1:");

        foreach (int num in s1)
        {
            Console.Write(num + " ");
        }

        // Display s2
        Console.WriteLine("\n\ns2:");

        foreach (int num in s2)
        {
            Console.Write(num + " ");
        }

        // Union
        Console.WriteLine("\n\nUnionWith:");

        HashSet<int> unionSet = new HashSet<int>(s1);
        unionSet.UnionWith(s2);

        foreach (int num in unionSet)
        {
            Console.Write(num + " ");
        }

        // Intersection
        Console.WriteLine("\n\nIntersectWith:");

        HashSet<int> intersectSet = new HashSet<int>(s1);
        intersectSet.IntersectWith(s2);

        foreach (int num in intersectSet)
        {
            Console.Write(num + " ");
        }

        // Difference
        Console.WriteLine("\n\nExceptWith:");

        HashSet<int> exceptSet = new HashSet<int>(s1);
        exceptSet.ExceptWith(s2);

        foreach (int num in exceptSet)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine("\n\nFinal Count: "
                          + students.Count);
    }
}