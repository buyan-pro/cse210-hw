using System;

class Program
{
    static void Main(string[] args)
    {
        // ------------------------------------------------------------
        // ORDER 1: Domestic Customer (USA)
        // ------------------------------------------------------------
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("John Doe", address1);
        Order order1 = new Order(customer1);

        Product prod1 = new Product("Wireless Mouse", "M102", 15.50, 2);
        Product prod2 = new Product("Mechanical Keyboard", "K400", 45.00, 1);
        Product prod3 = new Product("HDMI Cable 6ft", "C882", 8.25, 3);

        order1.AddProduct(prod1);
        order1.AddProduct(prod2);
        order1.AddProduct(prod3);

        // Display Order 1 Results
        Console.WriteLine("==================================================");
        Console.WriteLine("                    ORDER #1                      ");
        Console.WriteLine("==================================================");
        Console.Write(order1.GetPackingLabel());
        Console.WriteLine();
        Console.Write(order1.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Order Cost: ${order1.CalculateTotalCost():F2}");
        Console.WriteLine();

        // ------------------------------------------------------------
        // ORDER 2: International Customer (Canada)
        // ------------------------------------------------------------
        Address address2 = new Address("456 Maple Rd", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Jane Smith", address2);
        Order order2 = new Order(customer2);

        Product prod4 = new Product("27-inch 4K Monitor", "MON-27", 299.99, 1);
        Product prod5 = new Product("Ergonomic Desk Chair", "CH-ERGO", 120.00, 1);

        order2.AddProduct(prod4);
        order2.AddProduct(prod5);

        // Display Order 2 Results
        Console.WriteLine("==================================================");
        Console.WriteLine("                    ORDER #2                      ");
        Console.WriteLine("==================================================");
        Console.Write(order2.GetPackingLabel());
        Console.WriteLine();
        Console.Write(order2.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Order Cost: ${order2.CalculateTotalCost():F2}");
        Console.WriteLine("==================================================");
    }
}
