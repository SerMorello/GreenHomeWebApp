using GreenHomeWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace GreenHomeWebApp.Controllers
{
    public class ProductController : Controller
    {
        public string Index(Guid id)
        {
            Product productSearch = PorductRepository.GetProductById(id);

            if (productSearch != null)
            {
                return productSearch.ToString() + "\n" + productSearch.Description;
            }

                return "такого продукта нет!";
            }
        }
    }
