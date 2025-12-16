using System.ComponentModel.DataAnnotations;

namespace AuthApp.UI.Models
{
    public class LoginWith2FAViewModel
    {
        [Required]
        [Display(Name = "Security Code")]
        public string TwoFactorCode { get;set; } = string.Empty;
        [Display(Name = "Remember this machine")]
        public bool RememberMachine { get; set; } = false;
        public bool RememberMe { get; set; }
        public string ReturnUrl { get; set; }
    }
}
