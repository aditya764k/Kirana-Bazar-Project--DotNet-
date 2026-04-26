using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KiranaBazar.Pages;

public class LandingModel : PageModel
{
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    public string? ErrorMessage { get; set; }

    private const string ValidUsername = "admin";
    private const string ValidPassword = "admin123";

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("IsLoggedIn") == "true")
            return RedirectToPage("/Index");
        return Page();
    }

    public IActionResult OnPost()
    {
        if (Username == ValidUsername && Password == ValidPassword)
        {
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("Username", Username);
            return RedirectToPage("/Index");
        }
        ErrorMessage = "Invalid username or password.";
        return Page();
    }
}
