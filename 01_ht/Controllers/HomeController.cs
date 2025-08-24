using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _01_ht.Models;

namespace _01_ht.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult GeneralInfo()
    {
        return View();
    }
    public IActionResult MInfo()
    {
        return View();
    }
    public IActionResult VInfo()
    {
        return View();
    }
    public IActionResult CInfo()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
