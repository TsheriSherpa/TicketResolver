using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using TicketResolverBase.Components;
using TicketResolverBase.Data;
using TicketResolverBase.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Core services ─────────────────────────────────────────────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddRazorPages();
builder.Services.AddCascadingAuthenticationState();

// ── Auth ──────────────────────────────────────────────────────────
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath  = "/account/login";
        o.LogoutPath = "/account/logout";
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<LanguageService>();

// ── Data & app services ───────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite("Data Source=tickets.db"));
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddSingleton<TranslationService>();

// ── Localization ──────────────────────────────────────────────────
builder.Services.AddLocalization(o => o.ResourcesPath = "Resources");
builder.Services.AddHttpContextAccessor();

if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseStaticWebAssets();
}

var app = builder.Build();

// ── Seed database ─────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db  = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var usr = scope.ServiceProvider.GetRequiredService<UserService>();
    db.Database.EnsureCreated();
    await usr.SeedAdminAsync();
}

// ── Localization middleware ───────────────────────────────────────
var cultures = new[] { new CultureInfo("en"), new CultureInfo("fr") };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures     = cultures,
    SupportedUICultures   = cultures,
};
localizationOptions.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());
app.UseRequestLocalization(localizationOptions);

// ── Middleware pipeline ───────────────────────────────────────────
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// ── Language switcher ─────────────────────────────────────────────
app.MapGet("/set-language", (HttpContext ctx, string lang, string? returnUrl) =>
{
    ctx.Response.Cookies.Delete(CookieRequestCultureProvider.DefaultCookieName);
    ctx.Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(lang)),
        new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), Path = "/", IsEssential = true }
    );
    return Results.Redirect(returnUrl ?? "/");
});

app.MapRazorPages();

app.MapStaticAssets();
app.MapRazorComponents<TicketResolverBase.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
