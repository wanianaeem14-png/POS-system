using PosSystem.Models;
using project.model;
using project.service;

const string SUPABASE_URL = "https://gowuzsylkuosoxlijlgb.supabase.co";
const string SUPABASE_KEY = "sb_publishable_5MCZniAKnAi6vGYfsHK9gA_47mYmzb7";
const int LOW_STOCK_THRESHOLD = 5;

DatabaseService db = new(SUPABASE_URL, SUPABASE_KEY);
await db.InitAsync();
Console.WriteLine("Supabase se connect ho gaya!");

int choice;
do
{
    Console.WriteLine("\n====== POINT OF SALE (POS) SYSTEM ======");
    Console.WriteLine("1. View All Products");
    Console.WriteLine("2. Add New Product");
    Console.WriteLine("3. Stock-In (Restock Product)");
    Console.WriteLine("4. Create New Sale (Generate Invoice)");
    Console.WriteLine("5. View All Invoices");
    Console.WriteLine("6. Filter Products by Category");
    Console.WriteLine("7. Check Low-Stock Alerts");
    Console.WriteLine("8. Sales Analytics");
    Console.WriteLine("9. Update Product (Name/Price)");
    Console.WriteLine("10. Delete Product");
    Console.WriteLine("0. Exit");
    choice = ReadInt("Enter choice: ");

    try
    {
        switch (choice)
        {
            case 1: await ViewProducts(); break;
            case 2: await AddProduct(); break;
            case 3: await StockIn(); break;
            case 4: await CreateSale(); break;
            case 5: await ViewInvoices(); break;
            case 6: await FilterByCategory(); break;
            case 7: await LowStockAlerts(); break;
            case 8: await SalesAnalytics(); break;
            case 9: await UpdateProduct(); break;
            case 10: await DeleteProduct(); break;
            default:
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
} while (choice != 0);

// ================= HELPERS =================
static int ReadInt(string msg)
{
    while (true)
    {
        Console.Write(msg);
        if (int.TryParse(Console.ReadLine(), out int v))
        {
            return v;
        }

        Console.WriteLine("Invalid number!");
    }
}

static double ReadDouble(string msg)
{
    while (true)
    {
        Console.Write(msg);
        if (double.TryParse(Console.ReadLine(), out double v))
        {
            return v;
        }

        Console.WriteLine("Invalid number!");
    }
}

static string ReadText(string msg)
{
    Console.Write(msg);
    return Console.ReadLine() ?? "";
}

static void PrintHeader()
{
    Console.WriteLine("\nID   Name              Category      Price     Stock   Extra Info");
    Console.WriteLine("-----------------------------------------------------------------------");
}

static void PrintInvoice(int id, string date, string customer, List<InvoiceItemModel> items)
{
    Console.WriteLine("\n==========================================");
    Console.WriteLine($"INVOICE #{id} | Date: {date}");
    Console.WriteLine($"Customer: {customer}");
    Console.WriteLine("------------------------------------------");
    Console.WriteLine($"{"Item",-18}{"Qty",-8}{"Total",-10}");
    foreach (InvoiceItemModel it in items)
    {
        Console.WriteLine($"{it.ProductName,-18}{it.Quantity,-8}${it.SubTotal:F2}");
    }

    Console.WriteLine("------------------------------------------");
    Console.WriteLine($"GRAND TOTAL: ${items.Sum(i => i.SubTotal):F2}");
    Console.WriteLine("==========================================\n");
}

// ================= MENU FUNCTIONS =================
async Task ViewProducts()
{
    List<ProductModel> list = await db.GetProductsAsync();
    PrintHeader();
    foreach (ProductModel m in list)
    {
        ProductFactory.FromModel(m).DisplayDetails(); // Polymorphism
    }
}

async Task AddProduct()
{
    int type = ReadInt("Select Type (1 = General Product, 2 = Perishable Product): ");
    ProductModel m = new()
    {
        Name = ReadText("Enter Name: "),
        Category = ReadText("Enter Category: "),
        Price = ReadDouble("Enter Price: "),
        Stock = ReadInt("Enter Initial Stock: ")
    };

    if (type == 1)
    {
        m.ProductType = "General";
        m.WarrantyMonths = ReadInt("Enter Warranty (months): ");
    }
    else
    {
        m.ProductType = "Perishable";
        m.ExpiryDate = ReadText("Enter Expiry Date (YYYY-MM-DD): ");
    }

    await db.AddProductAsync(m);   // INSERT
    Console.WriteLine("Product added successfully!");
}

async Task StockIn()
{
    int id = ReadInt("Enter Product ID to restock: ");
    int qty = ReadInt("Enter Quantity to add: ");
    ProductModel? p = await db.GetProductByIdAsync(id);
    if (p == null) { Console.WriteLine("Product not found!"); return; }
    if (qty <= 0) { Console.WriteLine("Quantity must be positive!"); return; }

    await db.UpdateStockAsync(id, p.Stock + qty);   // UPDATE
    Console.WriteLine($"Stock updated! New stock for {p.Name}: {p.Stock + qty}");
}

async Task UpdateProduct()
{
    int id = ReadInt("Enter Product ID to update: ");
    ProductModel? p = await db.GetProductByIdAsync(id);
    if (p == null) { Console.WriteLine("Product not found!"); return; }

    string name = ReadText($"New Name (current: {p.Name}): ");
    double price = ReadDouble($"New Price (current: {p.Price}): ");
    await db.UpdateProductAsync(id, name, price);   // UPDATE
    Console.WriteLine("Product updated!");
}

async Task DeleteProduct()
{
    int id = ReadInt("Enter Product ID to delete: ");
    ProductModel? p = await db.GetProductByIdAsync(id);
    if (p == null) { Console.WriteLine("Product not found!"); return; }

    await db.DeleteProductAsync(id);   // DELETE
    Console.WriteLine($"{p.Name} deleted!");
}

async Task CreateSale()
{
    string customer = ReadText("Enter Customer Name: ");
    string date = ReadText("Enter Date (YYYY-MM-DD): ");
    List<InvoiceItemModel> items = [];

    string more = "y";
    while (more.ToLower() == "y")
    {
        int pId = ReadInt("Enter Product ID to buy: ");
        ProductModel? p = await db.GetProductByIdAsync(pId);

        if (p == null)
        {
            Console.WriteLine("Invalid Product ID!");
        }
        else
        {
            int qty = ReadInt($"Enter Quantity (Available: {p.Stock}): ");
            if (qty > 0 && p.Stock >= qty)
            {
                await db.UpdateStockAsync(p.Id, p.Stock - qty);  // real-time stock deduction
                items.Add(new InvoiceItemModel
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    UnitPrice = p.Price,
                    Quantity = qty
                });
                Console.WriteLine("Item added to invoice!");
            }
            else
            {
                Console.WriteLine("Insufficient stock!");
            }
        }
        more = ReadText("Add another item? (y/n): ");
    }

    if (items.Count > 0)
    {
        InvoiceModel inv = new() { InvoiceDate = date, CustomerName = customer };
        int newId = await db.AddInvoiceAsync(inv, items);   // INSERT
        PrintInvoice(newId, date, customer, items);
    }
    else
    {
        Console.WriteLine("Invoice cancelled (no items added).");
    }
}

async Task ViewInvoices()
{
    List<InvoiceModel> invoices = await db.GetInvoicesAsync();
    List<InvoiceItemModel> allItems = await db.GetAllInvoiceItemsAsync();
    if (invoices.Count == 0) { Console.WriteLine("No invoices yet."); return; }

    foreach (InvoiceModel inv in invoices)
    {
        List<InvoiceItemModel> its = [.. allItems.Where(i => i.InvoiceId == inv.Id)];
        PrintInvoice(inv.Id, inv.InvoiceDate, inv.CustomerName, its);
    }
}

async Task FilterByCategory()
{
    string cat = ReadText("Enter Category Name: ");
    List<ProductModel> list = [.. (await db.GetProductsAsync()).Where(p => p.Category.Equals(cat, StringComparison.OrdinalIgnoreCase))];  // LINQ Where

    Console.WriteLine($"\n--- Products in Category: {cat} ---");
    if (list.Count == 0) { Console.WriteLine("No products found in this category."); return; }
    PrintHeader();
    foreach (ProductModel m in list)
    {
        ProductFactory.FromModel(m).DisplayDetails();
    }
}

async Task LowStockAlerts()
{
    Console.WriteLine($"\n--- LOW STOCK ALERTS (Below {LOW_STOCK_THRESHOLD} units) ---");
    List<ProductModel> low = await db.GetLowStockAsync(LOW_STOCK_THRESHOLD);
    if (low.Count == 0) { Console.WriteLine("All products have sufficient stock."); return; }
    foreach (ProductModel p in low)
    {
        Console.WriteLine($"[ALERT] {p.Name} (ID: {p.Id}) has only {p.Stock} left!");
    }
}

async Task SalesAnalytics()
{
    List<InvoiceModel> invoices = await db.GetInvoicesAsync();
    List<InvoiceItemModel> items = await db.GetAllInvoiceItemsAsync();
    if (invoices.Count == 0) { Console.WriteLine("\nNo sales recorded yet."); return; }

    double totalRevenue = items.Sum(i => i.SubTotal);                     // LINQ Sum
    var top = items.GroupBy(i => i.ProductName)
                   .Select(g => new { Name = g.Key, Sold = g.Sum(x => x.Quantity) })
                   .OrderByDescending(x => x.Sold)
                   .FirstOrDefault();                                     // Top-selling

    Console.WriteLine("\n--- SALES ANALYTICS ---");
    Console.WriteLine($"Total Invoices Generated : {invoices.Count}");
    Console.WriteLine($"Total Sales Revenue      : ${totalRevenue:F2}");
    if (top != null)
    {
        Console.WriteLine($"Top-Selling Product      : {top.Name} ({top.Sold} units sold)");
    }
}
