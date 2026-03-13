using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketResolverBase.Services;

namespace TicketResolverBase.Pages.Account;

public class LoginModel : PageModel
{
    private readonly UserService _users;
    public LoginModel(UserService users) => _users = users;

    public string ErrorMessage { get; set; } = "";
    public string Email        { get; set; } = "";
    public string ReturnUrl    { get; set; } = "/";

    public void OnGet(string? returnUrl = "/")
    {
        ReturnUrl = returnUrl ?? "/";
    }

    public async Task<IActionResult> OnPostAsync(string email, string password, string? returnUrl = "/")
    {
        ReturnUrl = returnUrl ?? "/";
        Email     = email;

        var user = await _users.ValidateAsync(email, password);
        if (user == null)
        {
            ErrorMessage = "Invalid email or password.";
            return Page();
        }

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

        return LocalRedirect(string.IsNullOrEmpty(ReturnUrl) ? "/" : ReturnUrl);
    }
}
