using System;
using System.Collections.Generic;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        // Create List
        List<string> shoppingList = new List<string>();

        // Add Items
        shoppingList.Add("Milk");
        shoppingList.Add("Bread");
        shoppingList.Add("Omlet");

        Console.WriteLine("===== INITIAL LIST =====");
        PrintList(shoppingList);

        // Insert Item
        shoppingList.Insert(2, "Eggs");

        Console.WriteLine("\n===== AFTER INSERTING 'Eggs' AT INDEX 2 =====");
        PrintList(shoppingList);

        // Remove Item
        shoppingList.Remove("Bread");

        Console.WriteLine("\n===== AFTER REMOVING 'Bread' =====");
        PrintList(shoppingList);

        // Remove Item by Index
        shoppingList.RemoveAt(0);

        Console.WriteLine("\n===== AFTER REMOVING ITEM AT INDEX 0 =====");
        PrintList(shoppingList);

        // Add Multiple Items
        shoppingList.AddRange(new List<string>
        {
            "Butter",
            "Cheese"
        });

        Console.WriteLine("\n===== AFTER ADDING MULTIPLE ITEMS =====");
        PrintList(shoppingList);

        // Contains
        Console.WriteLine("\n===== CONTAINS METHOD =====");
        Console.WriteLine($"Contains Eggs? : {shoppingList.Contains("Eggs")}");

        // IndexOf
        Console.WriteLine("\n===== INDEX OF METHOD =====");
        Console.WriteLine($"Index of Omlet : {shoppingList.IndexOf("Omlet")}");

        // Count
        Console.WriteLine("\n===== TOTAL ITEMS =====");
        Console.WriteLine($"Count : {shoppingList.Count}");

        // Sort
        shoppingList.Sort();

        Console.WriteLine("\n===== AFTER SORTING =====");
        PrintList(shoppingList);

        // Reverse
        shoppingList.Reverse();

        Console.WriteLine("\n===== AFTER REVERSING =====");
        PrintList(shoppingList);

        // Clear (Uncomment to test)
        // shoppingList.Clear();

        // Console.WriteLine("\n===== AFTER CLEAR =====");
        // PrintList(shoppingList);
    }

    static void PrintList(List<string> list)
    {
        foreach (string item in list)
        {
            Console.WriteLine(item);
        }
    }
}