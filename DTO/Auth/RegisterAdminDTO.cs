using System.ComponentModel.DataAnnotations;

namespace Server.DTO.Auth
{
    public class RegisterAdminDTO
    {
        [StringLength(50, MinimumLength = 3)]
        public required string Username { get; set; }
        [StringLength(50, MinimumLength = 3)]
        public required string Password { get; set; }
    }
}
