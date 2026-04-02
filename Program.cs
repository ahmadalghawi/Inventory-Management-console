using System;

namespace InventoryManagement
{
    class Program
    {
        static Inventory inventory = new Inventory();

        static void Main(string[] args)
        {
            // Ensure inventory is saved when the process exits (debugger or unexpected exit)
            AppDomain.CurrentDomain.ProcessExit += (s, e) =>
            {
                try { inventory.SaveData(); }
                catch (Exception ex) { Console.WriteLine($"Failed to save data on exit: {ex.Message}"); }
            };

            bool running = true;
            while (running)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\n--- Inventory Management System ---");
                Console.ResetColor();
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Update Product");
                Console.WriteLine("3. Delete Product");
                Console.WriteLine("4. View All Products");
                Console.WriteLine("5. Generate Report");
                Console.WriteLine("6. Search Product");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("7. Exit");
                Console.ResetColor();
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine()?.Trim().ToLower();

                if (choice == "exit")
                {
                    choice = "7";
                }

                switch (choice)
                {
                    case "1":
                        AddProduct();
                        break;
                    case "2":
                        UpdateProduct();
                        break;
                    case "3":
                        DeleteProduct();
                        break;
                    case "4":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("\n--- View Options ---");
                        Console.ResetColor();
                        Console.WriteLine("1. Default (Order Added)");
                        Console.WriteLine("2. Sort by Name");
                        Console.WriteLine("3. Sort by Price");
                        Console.Write("Choose an option: ");
                        string sortChoice = Console.ReadLine();

                        if (sortChoice == "2") inventory.ViewProducts("name");
                        else if (sortChoice == "3") inventory.ViewProducts("price");
                        else inventory.ViewProducts();
                        break;
                    case "5":
                        inventory.GenerateReport();
                        break;
                    case "6":
                        SearchProduct();
                        break;
                    case "7":
                        running = false;
                        Console.WriteLine("Exiting program...");
                        // Save data on normal exit 
                        try { inventory.SaveData(); } catch (Exception ex) { Console.WriteLine($"Failed to save data on exit: {ex.Message}"); }
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void AddProduct()
        {
            try
            {
                int id;
                while (true)
                {
                    id = ReadInt("Enter Product ID: ");
                    if (inventory.ProductExists(id))
                    {
                        Console.WriteLine($"The id {id} is already used. Please choose another id.");
                    }
                    else
                    {
                        break;
                    }
                }

                Console.Write("Enter Product Name: ");
                string name = Console.ReadLine();
                decimal price = ReadDecimal("Enter Product Price: ");
                int quantity = ReadInt("Enter Product Quantity: ");

                Product newProduct = new Product(id, name, price, quantity);
                inventory.AddProduct(newProduct);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void DeleteProduct()
        {
            try
            {
                int id = ReadInt("Enter Product ID to delete: ");
                inventory.DeleteProduct(id);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void UpdateProduct()
        {
            try
            {
                int id = ReadInt("Enter Product ID to update: ");

                if (!inventory.ProductExists(id))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Product not found.");
                    Console.ResetColor();
                    return;
                }

                Console.Write("Enter new Product Name (leave blank to keep current): ");
                string name = Console.ReadLine();
                decimal price = ReadDecimal("Enter new Product Price (enter -1 or leave blank to keep current): ", -1);
                int quantity = ReadInt("Enter new Product Quantity (enter -1 or leave blank to keep current): ", -1);

                inventory.UpdateProduct(id, name, price, quantity);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void SearchProduct()
        {
            try
            {
                Console.Write("Enter Product ID or Name to search: ");
                string searchTerm = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Search term cannot be empty.");
                    Console.ResetColor();
                    return;
                }
                inventory.SearchProduct(searchTerm.Trim());
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        static int ReadInt(string prompt, int defaultValue = 0)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return defaultValue;
            if (int.TryParse(input, out int result)) return result;
            throw new FormatException("Invalid integer format.");
        }

        static decimal ReadDecimal(string prompt, decimal defaultValue = 0)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return defaultValue;
            if (decimal.TryParse(input, out decimal result)) return result;
            throw new FormatException("Invalid decimal format.");
        }
    }
}
