using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace KiranaBazar.Pages.Products;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Unit { get; set; } = "";
    public string? Supplier { get; set; }
}

public class CategoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;

    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public List<Product> Products { get; set; } = new();
    public List<CategoryItem> Categories { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? SelectedCategoryId { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet(string? search, int? categoryId)
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        { Response.Redirect("/"); return; }

        SearchTerm = search;
        SelectedCategoryId = categoryId;

        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            // Load categories for filter dropdown
            using (var cmd = new MySqlCommand("SELECT id, name FROM categories ORDER BY name", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    Categories.Add(new CategoryItem { Id = reader.GetInt32("id"), Name = reader.GetString("name") });
            }

            // Build product query with optional filters
            var sql = @"SELECT p.id, p.name, p.category_id, c.name AS category_name,
                               p.price, p.stock_quantity, p.unit, p.supplier
                        FROM products p
                        JOIN categories c ON p.category_id = c.id
                        WHERE 1=1";

            var parameters = new List<MySqlParameter>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " AND p.name LIKE @search";
                parameters.Add(new MySqlParameter("@search", $"%{search}%"));
            }
            if (categoryId.HasValue)
            {
                sql += " AND p.category_id = @catId";
                parameters.Add(new MySqlParameter("@catId", categoryId.Value));
            }
            sql += " ORDER BY p.name";

            using var cmd2 = new MySqlCommand(sql, connection);
            cmd2.Parameters.AddRange(parameters.ToArray());
            using var reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                Products.Add(new Product
                {
                    Id            = reader2.GetInt32("id"),
                    Name          = reader2.GetString("name"),
                    CategoryId    = reader2.GetInt32("category_id"),
                    CategoryName  = reader2.GetString("category_name"),
                    Price         = reader2.GetDecimal("price"),
                    StockQuantity = reader2.GetInt32("stock_quantity"),
                    Unit          = reader2.GetString("unit"),
                    Supplier      = reader2.IsDBNull(reader2.GetOrdinal("supplier")) ? null : reader2.GetString("supplier")
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Products/Index Error] {ex.Message}");
            ErrorMessage = "Could not load products. Please check the database connection.";
        }
    }
}
