using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace InventoryManagement
{
    public class Inventory
    {
        private List<Product> products;

        // private const string FilePath = "DataStore/inventory.json";
        // private const string ReportPath = "DataStore/InventoryReport.txt";
        // Use a stable data directory under the application's base directory so
        // paths are consistent whether running with `dotnet run` or in Visual Studio.
        private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "DataStore");
        private static readonly string FilePath = Path.Combine(DataDirectory, "inventory.json");
        private static readonly string ReportPath = Path.Combine(DataDirectory, "InventoryReport.txt");


        public Inventory()
        {
            LoadData();
        }

        private void LoadData()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath);
                    products = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading data: {ex.Message}");
                    products = new List<Product>();
                }
            }
            else
            {
                products = new List<Product>();
            }
        }

        public void SaveData()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(products, options);

                // Ensure file exists before writing
                var directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        public void AddProduct(Product product)
        {
            // Check for ID before adding
            if (products.Any(p => p.Id == product.Id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: Product with ID {product.Id} already exists.");
                Console.ResetColor();
                return;
            }
            products.Add(product);
            SaveData();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Product added successfully.");
            Console.ResetColor();
        }

        public void DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            // Check if product exists before trying to delete
            if (product != null)
            {
                products.Remove(product);
                SaveData();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Product deleted successfully.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Product not found.");
                Console.ResetColor();
            }
        }

        public void UpdateProduct(int id, string newName, decimal newPrice, int newQuantity)
        {
            // Find the product to update
            var product = products.FirstOrDefault(p => p.Id == id);
            // Check if product exists before trying to update
            if (product != null)
            {
                if (!string.IsNullOrWhiteSpace(newName)) product.Name = newName;
                if (newPrice >= 0) product.Price = newPrice;
                if (newQuantity >= 0) product.Quantity = newQuantity;
                SaveData();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Product updated successfully.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Product not found.");
                Console.ResetColor();
            }
        }

        public void ViewProducts(string sortBy = "id")
        {
            // Check if inventory is empty before trying to display
            if (products.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Inventory is empty.");
                Console.ResetColor();
                return;
            }

            IEnumerable<Product> sortedProducts = products;

            switch (sortBy.ToLower())
            {
                case "name":
                    sortedProducts = products.OrderBy(p => p.Name);
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("\n--- Current Inventory (Sorted by Name) ---");
                    Console.ResetColor();
                    break;
                case "price":
                    sortedProducts = products.OrderBy(p => p.Price);
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("\n--- Current Inventory (Sorted by Price) ---");
                    Console.ResetColor();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("\n--- Current Inventory ---");
                    Console.ResetColor();
                    break;
            }

            foreach (var product in sortedProducts)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                product.DisplayProductInfo();
                Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("-------------------------\n");
            Console.ResetColor();
        }

        public void GenerateReport()
        {
            if (products.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No products to report.");
                Console.ResetColor();
                return;
            }

            decimal totalValue = products.Sum(p => p.Price * p.Quantity);
            int totalItems = products.Sum(p => p.Quantity);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n--- Inventory Report ---");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"Total Products: {products.Count}");
            Console.WriteLine($"Total Stock Quantity: {totalItems}");
            Console.WriteLine($"Total Inventory Value: {totalValue:C}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("------------------------\n");
            Console.ResetColor();

            //save report to file
            // Ensure the directory for the report exists before writing
            var reportDirectory = Path.GetDirectoryName(ReportPath);
            if (!string.IsNullOrEmpty(reportDirectory) && !Directory.Exists(reportDirectory))
            {
                Directory.CreateDirectory(reportDirectory);
            }

            System.IO.File.WriteAllText(ReportPath, $"--- Inventory Report ---\nTotal Products: {products.Count}\nTotal Stock Quantity: {totalItems}\nTotal Inventory Value: {totalValue:C}\nDate: {DateTime.Now}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Report saved to {ReportPath}");
            Console.ResetColor();
        }

        public void SearchProduct(string searchTerm)
        {
            var matchingProducts = products.Where(p =>
                p.Id.ToString() == searchTerm ||
                p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (matchingProducts.Any())
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Found {matchingProducts.Count} match(es):");
                Console.ResetColor();
                foreach (var product in matchingProducts)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    product.DisplayProductInfo();
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Product not found.");
                Console.ResetColor();
            }
        }

        public bool ProductExists(int id)
        {
            return products.Any(p => p.Id == id);
        }
    }
}
