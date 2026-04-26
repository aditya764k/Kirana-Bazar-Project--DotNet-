using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.ComponentModel.DataAnnotations;

namespace KiranaBazar.Pages.Products;

public class CreateModel : PageModel
{
    private readonly IConfiguration _configuration;

    public CreateModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty]
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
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

    public void OnGet()
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        { Response.Redirect("/"); return; }

        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();
            LoadCategories(connection);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Products/Create GET Error] {ex.Message}");
        }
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
            catch (Exception ex) { Console.WriteLine($"[Create Reload Categories Error] {ex.Message}"); }
            return Page();
        }

        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            var sql = @"INSERT INTO products (name, category_id, price, stock_quantity, unit, supplier)
                        VALUES (@name, @catId, @price, @stock, @unit, @supplier)";
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@catId", CategoryId);
            cmd.Parameters.AddWithValue("@price", Price);
            cmd.Parameters.AddWithValue("@stock", StockQuantity);
            cmd.Parameters.AddWithValue("@unit", Unit);
            cmd.Parameters.AddWithValue("@supplier", (object?)Supplier ?? DBNull.Value);
            cmd.ExecuteNonQuery();

            TempData["SuccessMessage"] = $"✅ Product '{Name}' added successfully!";
            return RedirectToPage("/Products/Index");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Products/Create POST Error] {ex.Message}");
            ErrorMessage = "Failed to save the product. Please check the database and try again.";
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
