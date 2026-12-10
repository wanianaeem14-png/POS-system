using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace project.model
{
    [Table("products")]
    public class ProductModel : BaseModel
    {
        [PrimaryKey("id", shouldInsert: false)]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("category")]
        public string Category { get; set; } = "";

        [Column("price")]
        public double Price { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [Column("product_type")]
        public string ProductType { get; set; } = "General";

        [Column("warranty_months")]
        public int? WarrantyMonths { get; set; }

        [Column("expiry_date")]
        public string? ExpiryDate { get; set; }
    }
}