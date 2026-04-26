using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace KiranaBazar.Pages.Categories;

public class CategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public int ProductCount { get; set; }
}

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;

    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public List<CategoryViewModel> Categories { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        { Response.Redirect("/"); return; }

        var connStr = _configuration.GetConnectionString("DefaultConnection");
        try
        {
            using var connection = new MySqlConnection(connStr);
            connection.Open();

            var sql = @"SELECT c.id, c.name, c.description,
                               COUNT(p.id) AS product_count
                        FROM categories c
                        LEFT JOIN products p ON p.category_id = c.id
                        GROUP BY c.id, c.name, c.description
                        ORDER BY c.name";
            using var cmd = new MySqlCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Categories.Add(new CategoryViewModel
                {
                    Id           = reader.GetInt32("id"),
                    Name         = reader.GetString("name"),
                    Description  = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description"),
                    ProductCount = reader.GetInt32("product_count")
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Categories/Index Error] {ex.Message}");
            ErrorMessage = "Could not load categories. Please check the database connection.";
        }
    }
}
