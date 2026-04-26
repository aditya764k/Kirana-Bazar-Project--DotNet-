using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace KiranaBazar.Pages;

public class ProductSummary
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Unit { get; set; } = "";
    public string? Supplier { get; set; }
}

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;

    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public int LowStockCount { get; set; }
    public decimal TotalValue { get; set; }
    public List<ProductSummary> LowStockItems { get; set; } = new();

    public void OnGet()
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        { Response.Redirect("/"); return; }

        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            // Total Products
            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM products", connection))
                TotalProducts = Convert.ToInt32(cmd.ExecuteScalar());

            // Total Categories
            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM categories", connection))
                TotalCategories = Convert.ToInt32(cmd.ExecuteScalar());

            // Low Stock Count
            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM products WHERE stock_quantity < 10", connection))
                LowStockCount = Convert.ToInt32(cmd.ExecuteScalar());

            // Total Inventory Value
            using (var cmd = new MySqlCommand("SELECT IFNULL(SUM(price * stock_quantity), 0) FROM products", connection))
                TotalValue = Convert.ToDecimal(cmd.ExecuteScalar());

            // Low Stock Items
            var sql = @"SELECT p.id, p.name, c.name AS category_name, p.price, p.stock_quantity, p.unit, p.supplier
                        FROM products p
                        JOIN categories c ON p.category_id = c.id
                        WHERE p.stock_quantity < 10
                        ORDER BY p.stock_quantity ASC";
            using var reader = new MySqlCommand(sql, connection).ExecuteReader();
            while (reader.Read())
            {
                LowStockItems.Add(new ProductSummary
                {
                    Id           = reader.GetInt32("id"),
                    Name         = reader.GetString("name"),
                    CategoryName = reader.GetString("category_name"),
                    Price        = reader.GetDecimal("price"),
                    StockQuantity = reader.GetInt32("stock_quantity"),
                    Unit         = reader.GetString("unit"),
                    Supplier     = reader.IsDBNull(reader.GetOrdinal("supplier")) ? null : reader.GetString("supplier")
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Dashboard Error] {ex.Message}");
        }
    }
}
