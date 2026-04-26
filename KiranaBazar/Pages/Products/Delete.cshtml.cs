using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace KiranaBazar.Pages.Products;

public class DeleteModel : PageModel
{
    private readonly IConfiguration _configuration;

    public DeleteModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty] public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Unit { get; set; } = "";
    public string? Supplier { get; set; }
    public string? ErrorMessage { get; set; }

    public IActionResult OnGet(int id)
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            return Redirect("/");

        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            var sql = @"SELECT p.id, p.name, c.name AS category_name,
                               p.price, p.stock_quantity, p.unit, p.supplier
                        FROM products p
                        JOIN categories c ON p.category_id = c.id
                        WHERE p.id = @id";
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                ProductId     = reader.GetInt32("id");
                ProductName   = reader.GetString("name");
                CategoryName  = reader.GetString("category_name");
                Price         = reader.GetDecimal("price");
                StockQuantity = reader.GetInt32("stock_quantity");
                Unit          = reader.GetString("unit");
                Supplier      = reader.IsDBNull(reader.GetOrdinal("supplier")) ? null : reader.GetString("supplier");
            }
            else
            {
                return RedirectToPage("/Products/Index");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Products/Delete GET Error] {ex.Message}");
            ErrorMessage = "Failed to load product.";
        }
        return Page();
    }

    public IActionResult OnPost()
    {
        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            using var cmd = new MySqlCommand("DELETE FROM products WHERE id = @id", connection);
            cmd.Parameters.AddWithValue("@id", ProductId);
            cmd.ExecuteNonQuery();

            TempData["SuccessMessage"] = "🗑️ Product deleted successfully!";
            return RedirectToPage("/Products/Index");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Products/Delete POST Error] {ex.Message}");
            ErrorMessage = "Failed to delete the product. Please try again.";
            return Page();
        }
    }
}
