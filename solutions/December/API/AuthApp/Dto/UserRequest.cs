using System.ComponentModel.DataAnnotations;

namespace SecureWebApp.Dto
{
    public class UserRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}