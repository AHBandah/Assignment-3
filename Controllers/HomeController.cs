using Microsoft.AspNetCore.Mvc;
namespace StudentBookCorner.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
}
