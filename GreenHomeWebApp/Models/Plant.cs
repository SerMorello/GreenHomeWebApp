namespace GreenHomeWebApp.Models
{
    public class Plant
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        //originalPrice?: number;
        //public string Image { get; set; }
        //public string Category { get; set; }
        //difficulty: 'easy' | 'medium' | 'hard';
        //public string Light { get; set; }
        //public string Water { get; set; }
        //petSafe: boolean;
        //popular: boolean;
        //isLiked: boolean;

        public static Plant[] Plants = {
            new Plant { Id = 1, Name = "1", Price = 1, Description = "1" },
            new Plant { Id = 2, Name = "2", Price = 2, Description = "2" },
         new Plant { Id = 3, Name = "3", Price = 3, Description = "3" }
        };

        public static Plant[] GetPlant() => Plants;
    }
}
