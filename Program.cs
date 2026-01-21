using System;
using System.Collections.Generic;

class Program
{
    static List<FoodItem> inventory = new List<FoodItem>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\nFood Bank Inventory System");
            Console.WriteLine("1. Add Food Item");
            Console.WriteLine("2. Delete Food Item");
            Console.WriteLine("3. Print Food Items");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    AddFoodItem();
                    break;
                case "2":
                    DeleteFoodItem();
                    break;
                case "3":
                    PrintFoodItems();
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    static void AddFoodItem()
    {
        Console.Write("Enter food name: ");
        string name = Console.ReadLine();

        Console.Write("Enter category: ");
        string category = Console.ReadLine();

        int quantity;
        while (true)
        {
            Console.Write("Enter quantity: ");
            if (int.TryParse(Console.ReadLine(), out quantity) && quantity >= 0)
                break;
            Console.WriteLine("Quantity must be zero or greater.");
        }

        DateTime expiration;
        while (true)
        {
            Console.Write("Enter expiration date (MM/DD/YYYY): ");
            if (DateTime.TryParse(Console.ReadLine(), out expiration))
                break;
            Console.WriteLine("Invalid date format.");
        }

        FoodItem item = new FoodItem(name, category, quantity, expiration);
        inventory.Add(item);
        Console.WriteLine("Food item added.");
    }

    static void DeleteFoodItem()
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("No items to delete.");
            return;
        }

        PrintFoodItems();
        Console.Write("Enter item number to delete: ");

        int index;
        if (int.TryParse(Console.ReadLine(), out index) && index > 0 && index <= inventory.Count)
        {
            inventory.RemoveAt(index - 1);
            Console.WriteLine("Item removed.");
        }
        else
        {
            Console.WriteLine("Invalid selection.");
        }
    }

    static void PrintFoodItems()
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Inventory is empty.");
            return;
        }

        Console.WriteLine("\nCurrent Food Items:");
        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {inventory[i]}");
        }
    }
}
