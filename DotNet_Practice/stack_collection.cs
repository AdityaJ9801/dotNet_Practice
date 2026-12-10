using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> students = new Stack<string>();

        // Push
        students.Push("Rahul");
        students.Push("Nayan");
        students.Push("Aditya");
        students.Push("Rohan");

        Console.WriteLine("===== INITIAL STACK =====");

        foreach (string student in students)
        {
            Console.WriteLine(student);
        }

        // Count
        Console.WriteLine("\nCount : " + students.Count);

        // Peek
        Console.WriteLine("\nTop Element : "
                          + students.Peek());

        // Contains
        Console.WriteLine("\nContains Aditya : "
                          + students.Contains("Aditya"));

        // Pop
        Console.WriteLine("\nRemoved : "
                          + students.Pop());

        Console.WriteLine("\n===== AFTER POP =====");

        foreach (string student in students)
        {
            Console.WriteLine(student);
        }

        // ToArray
        Console.WriteLine("\n===== TO ARRAY =====");

        string[] arr = students.ToArray();

        foreach (string student in arr)
        {
            Console.WriteLine(student);
        }

        // TrimExcess
        students.TrimExcess();

        Console.WriteLine("\nTrimExcess Executed");

        // Clear
        // students.Clear();

        Console.WriteLine("\nFinal Count : "
                          + students.Count);
    }
}