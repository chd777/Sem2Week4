using System.ComponentModel.DataAnnotations;

namespace Sem2Week4.Dto.Request
{
    public class RegisterUserDto
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; }
        [Required, StringLength(50)]
        public string LastName { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Range(16,122)]
        public int Age { get; set; }    
    }
}
