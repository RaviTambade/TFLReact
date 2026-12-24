using System.ComponentModel.DataAnnotations;

namespace SecureWebApp.Dto
{
    public class CredentialRequest
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}