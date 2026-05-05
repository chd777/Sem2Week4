using System.ComponentModel.DataAnnotations;

namespace Sem2Week4.Dto.Request
{
    public class LoginUserDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}