using System.ComponentModel.DataAnnotations;

namespace Server.DTO.Products
{
    public class ProductCreateDto
    {
        [StringLength(100, MinimumLength = 3)]
        public required string Name { get; set; }

        public required string Category { get; set; }

        [Range(1.0, 1000000.0)]
        public required decimal Price { get; set; }

        public IFormFile? Photo { get; set; }
    }
}
