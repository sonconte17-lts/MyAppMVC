using Microsoft.AspNetCore.Mvc;

namespace MyAppMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Product");
}
