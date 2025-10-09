using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }

        public required Guid ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        public required int Quantity { get; set; }

        public required decimal Price { get; set; }

        public required Guid OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order? Order { get; set; }
    }
}
