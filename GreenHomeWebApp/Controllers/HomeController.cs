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


    public string Index(int id)
    {
        Plant[] plants = Plant.GetPlant();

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
