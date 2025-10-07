namespace Server.Models
{
    public class Product
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public required string Category { get; set; }

        public required decimal Price { get; set; }

        public string? ImagePath { get; set; }
    }
}
