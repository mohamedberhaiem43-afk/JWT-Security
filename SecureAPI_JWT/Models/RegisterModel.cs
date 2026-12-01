using System.ComponentModel.DataAnnotations;

namespace SecureAPI_JWT.Models
{
    public class RegisterModel
    {
        // 50 caractères max, comme les colonnes FirstName / LastName de ApplicationUser
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(128), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(256)]
        public string Password { get; set; } = string.Empty;
    }
}
