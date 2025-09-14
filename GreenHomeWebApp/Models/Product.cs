using System.Security.Cryptography;

namespace GreenHomeWebApp.Models
{
    public class Product
    {

        private Guid Id { get; } = Guid.NewGuid();
        public string Name { get; }
        public decimal Price { get; }
        public string Description { get; }


        //originalPrice?: number;
        //public string Image { get; set; }
        //public string Category { get; set; }
        //difficulty: 'easy' | 'medium' | 'hard';
        //public string Light { get; set; }
        //public string Water { get; set; }
        //petSafe: boolean;
        //popular: boolean;
        //isLiked: boolean;
        public Product(string name, decimal price, string description)
        {
            Name = name;
            Price = price;
            Description = description;
        }
        public Guid GetId() => Id;
        public override string ToString()
        {
            return $"{Id}\n{Name}\n{Price}";
        }
    }
}
