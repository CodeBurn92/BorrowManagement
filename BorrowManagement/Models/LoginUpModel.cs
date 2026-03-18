using System.ComponentModel.DataAnnotations;

namespace BorrowManagement.Models
{
    public class LoginUpModel
    {
        [Key]
        public int LoginId { get; set; }
        [Required]
        public string? UserName { get; set; }
        [Required]
        public string? Password { get; set; }
        public string? UserDisplayName { get; set; }
        public string? Email { get; set;}
        public string? PhoneNumber { get; set; }
        public string? EmailConfirmed { get; set; }
        public DateTime LogupDate { get; set; }
        public string? Address { get; set; }
        public string? IPaddress { get; set; }
    }
}
