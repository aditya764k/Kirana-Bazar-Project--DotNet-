using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.ComponentModel.DataAnnotations;

namespace KiranaBazar.Pages.Categories;

public class CreateModel : PageModel
{
    private readonly IConfiguration _configuration;

    public CreateModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty]
    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = "";

    [BindProperty]
    [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public string? ErrorMessage { get; set; }

    public void OnGet() 
    { 
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        { Response.Redirect("/"); return; }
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

            var sql = "INSERT INTO categories (name, description) VALUES (@name, @desc)";
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@desc", (object?)Description ?? DBNull.Value);
            cmd.ExecuteNonQuery();

            TempData["SuccessMessage"] = $"✅ Category '{Name}' added successfully!";
            return RedirectToPage("/Categories/Index");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Categories/Create POST Error] {ex.Message}");
            ErrorMessage = "Failed to save the category. Please try again.";
            return Page();
        }
    }
}
