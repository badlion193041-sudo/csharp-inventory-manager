class Program
{
    static void Main(string[] args)
    {
        var service = new InventoryService();
        bool running = true;

        Console.WriteLine(" Welcome to C# Inventory Manager");

        while (running)
        {
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Inventory");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Price: ");
                    decimal price = decimal.Parse(Console.ReadLine());
                    Console.Write("Quantity: ");
                    int qty = int.Parse(Console.ReadLine());
                    service.AddProduct(name, price, qty);
                    break;
                case "2":
                    service.DisplayInventory();
                    break;
                case "3":
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}