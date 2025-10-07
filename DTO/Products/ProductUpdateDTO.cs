using System.ComponentModel.DataAnnotations;

namespace Server.DTO.Products
{
    public class ProductUpdateDTO
    {
        [StringLength(100, MinimumLength = 3)]
        public string? Name { get; set; }

        public string? Category { get; set; }

        [Range(1.0, 1000000.0)]
        public decimal? Price { get; set; }

        public IFormFile? Photo { get; set; }
    }
}
