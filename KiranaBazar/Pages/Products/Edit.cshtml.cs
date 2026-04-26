using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.ComponentModel.DataAnnotations;

namespace KiranaBazar.Pages.Products;

public class EditModel : PageModel
{
    private readonly IConfiguration _configuration;

    public EditModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty] public int ProductId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(150)]
    public string Name { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Please select a category.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
    public int CategoryId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 999999.99, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Stock quantity is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Please select a unit.")]
    public string Unit { get; set; } = "";

    [BindProperty]
    public string? Supplier { get; set; }

    public List<CategoryItem> Categories { get; set; } = new();
    public string? ErrorMessage { get; set; }

    private void LoadCategories(MySqlConnection connection)
    {
        using var cmd = new MySqlCommand("SELECT id, name FROM categories ORDER BY name", connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            Categories.Add(new CategoryItem { Id = reader.GetInt32("id"), Name = reader.GetString("name") });
    }

    public IActionResult OnGet(int id)
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            return Redirect("/");

        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();
            LoadCategories(connection);

            using var cmd = new MySqlCommand(
                "SELECT id, name, category_id, price, stock_quantity, unit, supplier FROM products WHERE id = @id",
                connection);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                ProductId     = reader.GetInt32("id");
                Name          = reader.GetString("name");
                CategoryId    = reader.GetInt32("category_id");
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
            Console.WriteLine($"[Products/Edit GET Error] {ex.Message}");
            ErrorMessage = "Failed to load product data.";
        }
        return Page();
    }

    public IActionResult OnPost()
    {
        var connStr = _configuration.GetConnectionString("DefaultConnection");

        if (!ModelState.IsValid)
        {
            try
            {
                using var connection = new MySqlConnection(connStr);
                connection.Open();
                LoadCategories(connection);
            }
            catch (Exception ex) { Console.WriteLine($"[Edit Reload Error] {ex.Message}"); }
            return Page();
        }

        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            var sql = @"UPDATE products 
                        SET name=@name, category_id=@catId, price=@price,
                            stock_quantity=@stock, unit=@unit, supplier=@supplier
                        WHERE id=@id";
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@catId", CategoryId);
            cmd.Parameters.AddWithValue("@price", Price);
            cmd.Parameters.AddWithValue("@stock", StockQuantity);
            cmd.Parameters.AddWithValue("@unit", Unit);
            cmd.Parameters.AddWithValue("@supplier", (object?)Supplier ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", ProductId);
            cmd.ExecuteNonQuery();

            TempData["SuccessMessage"] = $"✅ Product '{Name}' updated successfully!";
            return RedirectToPage("/Products/Index");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Products/Edit POST Error] {ex.Message}");
            ErrorMessage = "Failed to update the product. Please try again.";
            try
            {
                using var connection = new MySqlConnection(connStr);
                connection.Open();
                LoadCategories(connection);
            }
            catch { }
            return Page();
        }
    }
}
