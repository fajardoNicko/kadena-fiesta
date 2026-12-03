using System.Security.Claims;
using KadenaFiesta.Domain;
using KadenaFiesta.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace KadenaFiesta.Controllers;

public sealed class AccountFormModel
{
    public string Mode { get; init; } = "login";
    public string? ReturnUrl { get; init; }
    public string? Username { get; init; }
    public string? Error { get; init; }
}

[Route("account")]
public sealed class AccountController : Controller
{
    private readonly UserAccounts _accounts;
    public AccountController(UserAccounts accounts) => _accounts = accounts;

    [HttpGet("login")]
    public IActionResult Login(string? returnUrl) => View("Form", new AccountFormModel { Mode = "login", ReturnUrl = returnUrl });

    [HttpPost("login")]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl)
    {
        var user = _accounts.Verify(username, password);
        if (user == null)
            return View("Form", new AccountFormModel { Mode = "login", ReturnUrl = returnUrl, Username = username, Error = "Mali ang username o password. Please try again." });
        await SignIn(user);
        TempData["Success"] = user.IsAdmin ? $"Welcome back, {user.Username}! You can author Original presentations." : $"Welcome back, {user.Username}!";
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : Redirect("/");
    }

    [HttpGet("register")]
    public IActionResult Register(string? returnUrl) => View("Form", new AccountFormModel { Mode = "register", ReturnUrl = returnUrl });

    [HttpPost("register")]
    public async Task<IActionResult> Register(string username, string password, string confirm, string? returnUrl)
    {
        try
        {
            var user = _accounts.Register(username, password, confirm);
            await SignIn(user);
            TempData["Success"] = $"Maligayang pagdating, {user.Username}! Pick a topic and create your first revised copy.";
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : Redirect("/");
        }
        catch (KadenaException ex)
        {
            return View("Form", new AccountFormModel { Mode = "register", ReturnUrl = returnUrl, Username = username, Error = ex.Message });
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "You have been signed out. Unsaved revised copies are kept until the app restarts.";
        return Redirect("/");
    }

    [HttpGet("denied")]
    public IActionResult Denied()
    {
        Response.StatusCode = 403;
        ViewData["Code"] = 403;
        return View("~/Views/Shared/Error.cshtml");
    }

    private Task SignIn(AppUser user)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }
}
