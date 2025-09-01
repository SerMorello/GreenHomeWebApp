using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GreenHomeWebApp.Models;

namespace GreenHomeWebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public string Index()
    {
        Plant[] plants = {
            new Plant { Id = 1, Name = "1", Price = 1, Description = "1" },
            new Plant { Id = 2, Name = "2", Price = 2, Description = "2" },
         new Plant { Id = 3, Name = "3", Price = 3, Description = "3" }
        };
        string plantsList = $@"
{plants[0].Id}
{plants[0].Name}
{plants[0].Price}

{plants[1].Id}
{plants[1].Name}
{plants[1].Price}

{plants[2].Id}
{plants[2].Name}
{plants[2].Price}
";
        return plantsList;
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
