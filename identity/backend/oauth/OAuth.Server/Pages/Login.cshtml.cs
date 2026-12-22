using System.ComponentModel.DataAnnotations;
using Identity.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OAuth.Server.Pages;

public sealed class LoginModel(SignInManager<DomainUser> signInManager) : PageModel
{
    private readonly SignInManager<DomainUser> _signInManager = signInManager;

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public sealed class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public void OnGet()
    {
        ReturnUrl = NormalizeReturnUrl(ReturnUrl);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ReturnUrl = NormalizeReturnUrl(ReturnUrl);
        var rawEmail = Request.Form["Input.Email"].ToString();
        var rawPassword = Request.Form["Input.Password"].ToString();
        if (!ModelState.IsValid)
        {
            var errors = ModelState
        .Where(kvp => kvp.Value?.Errors.Count > 0)
        .Select(kvp => $"{kvp.Key}: {string.Join(", ", kvp.Value!.Errors.Select(e => e.ErrorMessage))}");

            ErrorMessage = string.Join(" | ", errors);
            return Page();
        }

        var result = await _signInManager.PasswordSignInAsync(
            Input.Email,
            Input.Password,
            isPersistent: true,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            ErrorMessage = "Invalid username or password.";
            return Page();
        }

        return LocalRedirect(ReturnUrl);
    }

    private static string NormalizeReturnUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return "/";

        if (url.StartsWith("//") || url.StartsWith("/\\"))
            return "/";

        if (url.StartsWith("~/"))
            return url;

        return Uri.TryCreate(url, UriKind.Relative, out _) ? url : "/";
    }
}