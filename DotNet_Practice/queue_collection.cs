using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Create Queue
        Queue<string> students = new Queue<string>();

        // Enqueue()
        students.Enqueue("Rahul");
        students.Enqueue("Nayan");
        students.Enqueue("Aditya");
        students.Enqueue("Rohan");

        Console.WriteLine("===== INITIAL QUEUE =====");

        foreach (string student in students)
        {
            Console.WriteLine(student);
        }

        // Count
        Console.WriteLine("\nCount : " + students.Count);

        // Peek
        Console.WriteLine("\nFront Element (Peek) : "
                          + students.Peek());

        // Contains
        Console.WriteLine("\nContains 'Aditya' : "
                          + students.Contains("Aditya"));

        Console.WriteLine("Contains 'Aman' : "
                          + students.Contains("Aman"));

        // Dequeue
        Console.WriteLine("\nRemoved Element (Dequeue) : "
                          + students.Dequeue());

        Console.WriteLine("\n===== QUEUE AFTER DEQUEUE =====");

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

        // CopyTo
        Console.WriteLine("\n===== COPY TO ARRAY =====");

        string[] names = new string[students.Count];

        students.CopyTo(names, 0);

        foreach (string student in names)
        {
            Console.WriteLine(student);
        }

        // TrimExcess
        students.TrimExcess();

        Console.WriteLine("\nTrimExcess Executed Successfully");

        // Display Final Queue
        Console.WriteLine("\n===== FINAL QUEUE =====");

        foreach (string student in students)
        {
            Console.WriteLine(student);
        }

        Console.WriteLine("\nFinal Count : "
                          + students.Count);

        // Clear
        students.Clear();

        Console.WriteLine("\nAfter Clear()");
        Console.WriteLine("Count : "
                          + students.Count);
    }
}