using System.Text.Json;
using System.Text.Json.Serialization;

public class InventoryService
{
    private readonly string _filePath = "inventory.json";
    private List<Product> _inventory = new List<Product>();

    public InventoryService()
    {
        LoadInventory();
    }

    private void LoadInventory()
    {
        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);
            _inventory = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
        }
    }

    private void SaveInventory()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(_inventory, options);
        File.WriteAllText(_filePath, json);
    }

    public void AddProduct(string name, decimal price, int quantity)
    {
        int newId = _inventory.Count > 0 ? _inventory.Max(p => p.Id) + 1 : 1;
        _inventory.Add(new Product(newId, name, price, quantity));
        SaveInventory();
        Console.WriteLine($"✅ Product '{name}' added successfully!");
    }

    public void DisplayInventory()
    {
        Console.WriteLine("\n--- Current Inventory ---");
        // Using LINQ to filter and sort
        var items = _inventory.OrderBy(p => p.Name);

        if (!items.Any())
        {
            Console.WriteLine("No items found.");
            return;
        }

        foreach (var item in items)
        {
            Console.WriteLine(item.ToString());
        }
        Console.WriteLine("-------------------------\n");
    }
}