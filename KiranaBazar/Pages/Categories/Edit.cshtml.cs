using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.ComponentModel.DataAnnotations;

namespace KiranaBazar.Pages.Categories;

public class EditModel : PageModel
{
    private readonly IConfiguration _configuration;

    public EditModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty] public int CategoryId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = "";

    [BindProperty]
    [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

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

            using var cmd = new MySqlCommand(
                "SELECT id, name, description FROM categories WHERE id = @id", connection);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                CategoryId  = reader.GetInt32("id");
                Name        = reader.GetString("name");
                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description");
            }
            else
            {
                return RedirectToPage("/Categories/Index");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Categories/Edit GET Error] {ex.Message}");
            ErrorMessage = "Failed to load category data.";
        }
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            var sql = "UPDATE categories SET name=@name, description=@desc WHERE id=@id";
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@desc", (object?)Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", CategoryId);
            cmd.ExecuteNonQuery();

            TempData["SuccessMessage"] = $"✅ Category '{Name}' updated successfully!";
            return RedirectToPage("/Categories/Index");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Categories/Edit POST Error] {ex.Message}");
            ErrorMessage = "Failed to update the category. Please try again.";
            return Page();
        }
    }
}
