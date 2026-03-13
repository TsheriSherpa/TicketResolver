using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketResolverBase.Services;

namespace TicketResolverBase.Pages.Account;

public class SignupModel : PageModel
{
    private readonly UserService _users;
    public SignupModel(UserService users) => _users = users;

    public string ErrorMessage { get; set; } = "";
    public string FullName     { get; set; } = "";
    public string Email        { get; set; } = "";

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string fullName, string email, string password)
    {
        FullName = fullName;
        Email    = email;

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage = "All fields are required.";
            return Page();
        }

        if (password.Length < 6)
        {
            ErrorMessage = "Password must be at least 6 characters.";
            return Page();
        }

        if (await _users.EmailExistsAsync(email))
        {
            ErrorMessage = "An account with this email already exists.";
            return Page();
        }

        var user = await _users.CreateAsync(fullName, email, password);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name,  user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role,  user.Role.ToString()),
        };

        var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });

        return Redirect("/");
    }
}
