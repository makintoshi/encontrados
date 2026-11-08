using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

public sealed class PrivacyController : Controller
{
    [HttpGet("/privacidade")]
    public IActionResult Index() => View();
}
