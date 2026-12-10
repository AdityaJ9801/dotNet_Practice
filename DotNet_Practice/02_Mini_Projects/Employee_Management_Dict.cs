using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<int, string> employees = new Dictionary<int, string>();

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== EMPLOYEE MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Search Employee");
            Console.WriteLine("3. Display All Employees");
            Console.WriteLine("4. Remove Employee");
            Console.WriteLine("5. Exit");

            Console.Write("Enter Choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddEmployee();
                    break;

                case 2:
                    SearchEmployee();
                    break;

                case 3:
                    DisplayEmployees();
                    break;

                case 4:
                    RemoveEmployee();
                    break;

                case 5:
                    Console.WriteLine("Thank You!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

        } while (choice != 5);
    }

    // Method 1 : Add Employee
    static void AddEmployee()
    {
        Console.Write("Enter Employee ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        if (employees.ContainsKey(id))
        {
            Console.WriteLine("Employee ID already exists!");
            return;
        }

        Console.Write("Enter Employee Name: ");
        string name = Console.ReadLine();

        employees.Add(id, name);

        Console.WriteLine("Employee Added Successfully.");
    }

    // Method 2 : Search Employee
    static void SearchEmployee()
    {
        Console.Write("Enter Employee ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        if (employees.ContainsKey(id))
        {
            Console.WriteLine("\nEmployee Found");
            Console.WriteLine("Employee ID   : " + id);
            Console.WriteLine("Employee Name : " + employees[id]);
        }
        else
        {
            Console.WriteLine("Employee Not Found!");
        }
    }

    // Method 3 : Display All Employees
    static void DisplayEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No Employees Available!");
            return;
        }

        Console.WriteLine("\n===== EMPLOYEE LIST =====");

        foreach (KeyValuePair<int, string> emp in employees)
        {
            Console.WriteLine(
                "ID : " + emp.Key +
                "   Name : " + emp.Value);
        }
    }

    // Method 4 : Remove Employee
    static void RemoveEmployee()
    {
        Console.Write("Enter Employee ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        if (employees.Remove(id))
        {
            Console.WriteLine("Employee Removed Successfully.");
        }
        else
        {
            Console.WriteLine("Employee Not Found!");
        }
    }
}