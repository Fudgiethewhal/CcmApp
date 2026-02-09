using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class AuthController : Controller
{
  private readonly UserRepo _users;
  public AuthController(UserRepo users) => _users = users;

  [HttpGet]
  public IActionResult Login() => View();

  [HttpPost]
  public async Task<IActionResult> Login(string email, string password)
  {
    var user = await _users.ByEmail(email);
    if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
    {
      ViewBag.Error = "Invalid login.";
      return View();
    }

    var claims = new List<Claim>
    {
      new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
      new Claim(ClaimTypes.Name, user.FullName),
      new Claim(ClaimTypes.Email, user.Email),
      new Claim(ClaimTypes.Role, user.Role),
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    return RedirectToAction("Index", "Home");
  }

  public async Task<IActionResult> Logout()
  {
    await HttpContext.SignOutAsync();
    return RedirectToAction("Login");
  }

  public IActionResult Denied() => View();
}
