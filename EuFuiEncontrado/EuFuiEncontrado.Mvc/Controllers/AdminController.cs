using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using EuFuiEncontrado.Mvc.Security;
using EuFuiEncontrado.Mvc.ViewModels.Admin;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

[Route("admin")]
public class AdminController(AdminAuthenticationService authenticationService, ILogger<AdminController> logger) : Controller
{
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null) =>
        View(new AdminLoginViewModel { ReturnUrl = returnUrl });

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (!authenticationService.Validate(model.Username, model.Password))
        {
            ModelState.AddModelError(string.Empty, "Usuário ou senha inválidos.");
            logger.LogWarning("Tentativa de login administrativo inválida.");
            return View(model);
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, model.Username),
            new Claim(ClaimTypes.Name, model.Username),
            new Claim(ClaimTypes.Role, "Administrator")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = true
            });

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        return RedirectToAction("Index", "AdminArticles");
    }

    [HttpPost("logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet("")]
    [Authorize]
    public IActionResult Index() => RedirectToAction("Index", "AdminArticles");
}
