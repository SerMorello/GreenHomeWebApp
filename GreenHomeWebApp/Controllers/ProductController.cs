using GreenHomeWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace GreenHomeWebApp.Controllers
{
    public class ProductController : Controller
    {
        public string Index(int id)
        {
            Plant[] plants = Plant.GetPlant();

            string plantsList = "ошибка";

            if (id == 1)
            {
                plantsList = $@"
{plants[0].Id}
{plants[0].Name}
{plants[0].Price}
{plants[0].Description}";
            }
            if (id == 2)
            {
                plantsList = $@"
{plants[1].Id}
{plants[1].Name}
{plants[1].Price}
{plants[1].Description}";
            }
            if (id == 3)
            {
                plantsList = $@"
{plants[2].Id}
{plants[2].Name}
{plants[2].Price}
{plants[2].Description}";
            }
            return plantsList;
        }
    }
}
