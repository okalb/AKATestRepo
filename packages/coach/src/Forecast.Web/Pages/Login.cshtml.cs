using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Forecast.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace Forecast.Web.Pages;

/// <summary>Authenticates local app credentials without Microsoft Entra consent dependencies.</summary>
[AllowAnonymous, EnableRateLimiting("login")]
public sealed class LoginModel(AccountService accounts, ILogger<LoginModel> logger) : PageModel
{
    /// <summary>The fixed local account username.</summary>
    [BindProperty, Required, StringLength(64)]
    public string Username { get; set; } = string.Empty;

    /// <summary>A transient password; never logged or persisted in plaintext.</summary>
    [BindProperty, Required, StringLength(128)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Displays local sign-in.</summary>
    public void OnGet() { }

    /// <summary>Issues a bounded secure session only after server-side role resolution.</summary>
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var account = accounts.Authenticate(Username.Trim().ToLowerInvariant(), Password, DateTimeOffset.UtcNow);
        Password = string.Empty;
        if (account is null)
        {
            logger.LogWarning("Local login denied");
            ModelState.AddModelError(string.Empty, "Sign-in failed. Check your credentials or wait for lockout to expire.");
            return Page();
        }
        var identity = new ClaimsIdentity([
            new Claim(ClaimTypes.Name, account.Username),
            new Claim(ClaimTypes.Role, account.Role)
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return RedirectToPage("/Index");
    }
}
