using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Models
{
    public class Order
    {
        public Guid Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public required string UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }

        public required decimal TotalPrice { get; set; }
    }
}
