namespace project.model
{
    public abstract class Product(int id, string name, string category, double price, int stock)
    {
        public int Id { get; } = id;
        public string Name { get; } = name;
        public string Category { get; } = category;
        public double Price { get; } = price;
        public int Stock { get; } = stock;

        public abstract void DisplayDetails();
    }

    public class GeneralProduct(int id, string name, string category, double price, int stock, int warranty) : Product(id, name, category, price, stock)
    {
        public int WarrantyMonths { get; } = warranty;

        public override void DisplayDetails() =>
            Console.WriteLine($"{Id,-5}{Name,-18}{Category,-14}${Price,-9:F2}{Stock,-8}Warranty: {WarrantyMonths} mos");
    }

    public class PerishableProduct(int id, string name, string category, double price, int stock, string expiry) : Product(id, name, category, price, stock)
    {
        public string ExpiryDate { get; } = expiry;

        public override void DisplayDetails() =>
            Console.WriteLine($"{Id,-5}{Name,-18}{Category,-14}${Price,-9:F2}{Stock,-8}Expires: {ExpiryDate}");
    }

    // Database record <-> Domain class conversion
    public static class ProductFactory
    {
        public static Product FromModel(ProductModel m)
        {
            string name = m.Name ?? "";
            string category = m.Category ?? "";

            return string.Equals(m.ProductType, "Perishable", StringComparison.OrdinalIgnoreCase)
                ? new PerishableProduct(
                    m.Id,
                    name,
                    category,
                    m.Price,
                    m.Stock,
                    m.ExpiryDate ?? "N/A"
                )
                : new GeneralProduct(
                m.Id,
                name,
                category,
                m.Price,
                m.Stock,
                m.WarrantyMonths ?? 0
            );
        }

        public static ProductModel ToModel(Product product) =>
            product switch
            {
                PerishableProduct p => new ProductModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Category = p.Category,
                    Price = p.Price,
                    Stock = p.Stock,
                    ProductType = "Perishable",
                    WarrantyMonths = null,
                    ExpiryDate = p.ExpiryDate == "N/A" ? null : p.ExpiryDate
                },
                GeneralProduct g => new ProductModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    Category = g.Category,
                    Price = g.Price,
                    Stock = g.Stock,
                    ProductType = "General",
                    WarrantyMonths = g.WarrantyMonths,
                    ExpiryDate = null
                },
                _ => throw new ArgumentException($"Unsupported product type: {product.GetType().Name}")
            };
    }
}