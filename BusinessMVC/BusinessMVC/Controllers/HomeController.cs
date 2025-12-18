using Microsoft.AspNetCore.Mvc;

namespace BusinessMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
