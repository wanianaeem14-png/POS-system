using PosSystem.Models;
using project.model;
using Supabase;
using static Supabase.Postgrest.Constants;

namespace project.service
{
    public class DatabaseService
    {
        private readonly Client _client;

        public DatabaseService(string url, string key)
        {
            _client = new Client(url, key,
                new SupabaseOptions { AutoConnectRealtime = false });
        }

        public async Task InitAsync() => await _client.InitializeAsync();

        // ---------- PRODUCTS ----------
        public async Task<List<ProductModel>> GetProductsAsync()
        {
            var res = await _client.From<ProductModel>()
                .Order(x => x.Id, Ordering.Ascending)
                .Get();
            return res.Models;
        }

        public async Task<ProductModel?> GetProductByIdAsync(int id) =>
            await _client.From<ProductModel>().Where(x => x.Id == id).Single();

        public async Task<List<ProductModel>> GetLowStockAsync(int threshold)
        {
            var res = await _client.From<ProductModel>()
                .Where(x => x.Stock < threshold)
                .Get();
            return res.Models;
        }

        // INSERT
        public async Task AddProductAsync(ProductModel p) =>
            await _client.From<ProductModel>().Insert(p);

        // UPDATE (stock)
        public async Task UpdateStockAsync(int id, int newStock) =>
            await _client.From<ProductModel>()
                .Where(x => x.Id == id)
                .Set(x => x.Stock, newStock)
                .Update();

        // UPDATE (name + price)
        public async Task UpdateProductAsync(int id, string name, double price) =>
            await _client.From<ProductModel>()
                .Where(x => x.Id == id)
                .Set(x => x.Name, name)
                .Set(x => x.Price, price)
                .Update();

        // DELETE
        public async Task DeleteProductAsync(int id) =>
            await _client.From<ProductModel>().Where(x => x.Id == id).Delete();

        // ---------- INVOICES ----------
        public async Task<int> AddInvoiceAsync(InvoiceModel inv, List<InvoiceItemModel> items)
        {
            var res = await _client.From<InvoiceModel>().Insert(inv);
            var saved = res.Models.FirstOrDefault()
                ?? throw new InvalidOperationException("Failed to insert invoice and retrieve generated ID.");

            if (items.Count > 0)
            {
                foreach (var item in items) item.InvoiceId = saved.Id;
                await _client.From<InvoiceItemModel>().Insert(items);
            }

            return saved.Id;
        }

        public async Task<List<InvoiceModel>> GetInvoicesAsync()
        {
            var res = await _client.From<InvoiceModel>().Get();
            return res.Models;
        }

        public async Task<List<InvoiceItemModel>> GetAllInvoiceItemsAsync()
        {
            var res = await _client.From<InvoiceItemModel>().Get();
            return res.Models;
        }
    }
}