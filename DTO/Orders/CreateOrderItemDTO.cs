using System.ComponentModel.DataAnnotations;

namespace Server.DTO.Orders
{
    public class CreateOrderItemDTO
    {
        public required Guid ProductId { get; set; }

        [Range(1, 100)]
        public required int Quantity { get; set; }

        [Range(1.0, 1000000.0)]
        public required decimal Price { get; set; }
    }
}
