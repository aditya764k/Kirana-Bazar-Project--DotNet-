using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace KiranaBazar.Pages.Categories;

public class DeleteModel : PageModel
{
    private readonly IConfiguration _configuration;

    public DeleteModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty] public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public string? Description { get; set; }
    public int ProductCount { get; set; }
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

            // Get category details + product count
            var sql = @"SELECT c.id, c.name, c.description,
                               COUNT(p.id) AS product_count
                        FROM categories c
                        LEFT JOIN products p ON p.category_id = c.id
                        WHERE c.id = @id
                        GROUP BY c.id, c.name, c.description";
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                CategoryId   = reader.GetInt32("id");
                CategoryName = reader.GetString("name");
                Description  = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description");
                ProductCount = reader.GetInt32("product_count");
            }
            else
            {
                return RedirectToPage("/Categories/Index");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Categories/Delete GET Error] {ex.Message}");
            ErrorMessage = "Failed to load category.";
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

            // Safety check — prevent deleting if products exist
            using (var checkCmd = new MySqlCommand(
                "SELECT COUNT(*) FROM products WHERE category_id = @id", connection))
            {
                checkCmd.Parameters.AddWithValue("@id", CategoryId);
                var count = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (count > 0)
                {
                    ErrorMessage = $"Cannot delete: {count} product(s) are linked to this category.";
                    // Reload page data
                    return OnGet(CategoryId);
                }
            }

            using var cmd = new MySqlCommand("DELETE FROM categories WHERE id = @id", connection);
            cmd.Parameters.AddWithValue("@id", CategoryId);
            cmd.ExecuteNonQuery();

            TempData["SuccessMessage"] = "🗑️ Category deleted successfully!";
            return RedirectToPage("/Categories/Index");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Categories/Delete POST Error] {ex.Message}");
            ErrorMessage = "Failed to delete the category. Please try again.";
            return Page();
        }
    }
}
