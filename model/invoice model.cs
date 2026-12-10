using System.Text.Json.Serialization;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PosSystem.Models
{
    [Table("invoices")]
    public class InvoiceModel : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("invoice_date")] public string InvoiceDate { get; set; } = "";
        [Column("customer_name")] public string CustomerName { get; set; } = "";
    }

    [Table("invoice_items")]
    public class InvoiceItemModel : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("invoice_id")] public int InvoiceId { get; set; }
        [Column("product_id")] public int ProductId { get; set; }
        [Column("product_name")] public string ProductName { get; set; } = "";
        [Column("unit_price")] public double UnitPrice { get; set; }
        [Column("quantity")] public int Quantity { get; set; }

        [JsonIgnore]
        public double SubTotal => UnitPrice * Quantity;
    }
}