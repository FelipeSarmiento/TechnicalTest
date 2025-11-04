using Microsoft.AspNetCore.Mvc;

namespace TechnicalTest_Backend.Controllers;

[ApiController]
public class AlertController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}