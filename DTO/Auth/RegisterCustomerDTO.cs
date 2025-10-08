using System.ComponentModel.DataAnnotations;

namespace Server.DTO.Auth
{
    public class RegisterCustomerDTO
    {
        [StringLength(50, MinimumLength = 3)]
        public required string Username { get; set; }
    }
}
