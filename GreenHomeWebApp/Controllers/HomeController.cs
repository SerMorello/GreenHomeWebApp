using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GreenHomeWebApp.Models;
using GreenHomeWebApp;

namespace GreenHomeWebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public string Index(int id)
    {
        string result="";

        foreach (var product in PorductRepository.products)
        {
            result += $"{product}\n\n";
        }
        return result;
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
