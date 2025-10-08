using System.ComponentModel.DataAnnotations;

namespace Server.DTO.Auth
{
    public class LoginDTO
    {
        [StringLength(50, MinimumLength = 3)]
        public required string Username { get; set; }
        public string? Password { get; set; } = null;
    }
}
