using System.ComponentModel.DataAnnotations;

namespace Gestoria.Model
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; } = false;
        public string returnUrl { get; set; }
    }
}
