using GreenHomeWebApp.Models;
using Microsoft.AspNetCore.SignalR;

namespace GreenHomeWebApp
{
    public static class PorductRepository
    {
        public static List<Product> products = new List<Product>()
    {
        new Product ("Монстера деликатезная", 2500, "Монстера деликатезная — это эффектное тропическое растение с крупными резными листьями, которое идеально подходит для создания уютной атмосферы в доме. Это растение быстро растет и может достигать внушительных размеров, что делает его отличным акцентом в интерьере."),
        new Product ("Фикус лирата", 3200, "Величественное растение с крупными листьями необычной лировидной формы. В природе достигает 12-15 метров в высоту. Листья могут вырастать до 50-60 см в длину и 20-30 см в ширину."),
        new Product ("Потос золотистый", 800, "Эффектная ампельная лиана с яркими золотисто-зелёными листьями. Растение также известно под названиями: эпипремнум золотистый, дьявольский плющ, золотой потос.")
    };
       public static Product GetProductById(Guid id)
        {
            foreach (var product in products)
            {
                if (product.GetId() == id)
                {
                    return product;
                }
            }

            return null;
        }
    }
}
