using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebChat.Controllers;

public class AuthController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost] // Явно указываем путь, чтобы он совпадал с $.post('/auth') из JS
    public async Task<IActionResult> Index(string username)
    {
        var role = username == "admin" ? "admin" : "user";
        await Authenticate(username, role);
        return Ok(new { role });
    }

    private async Task Authenticate(string userName, string role)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimsIdentity.DefaultNameClaimType, userName),
            new Claim(ClaimTypes.Role, role) // Исправлено: ClaimTypes (без s в начале)
        };

        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var identity = new ClaimsIdentity(claims, scheme);
        await HttpContext.SignInAsync(scheme, new ClaimsPrincipal(identity));
    }
}