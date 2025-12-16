using System.ComponentModel.DataAnnotations;

namespace AuthApp.UI.Models
{
    public class RequestPasswordResetViewModel
    {
        [Required(ErrorMessage = "Email address is required.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        public string? ReturnUrl { get; set; }
    }

}
