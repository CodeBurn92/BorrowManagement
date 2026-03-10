using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace BorrowManagement.Models
{
    public class CustomerModel
    {
        [Key]
        public int CustomerId { get; set; }
        [Required]
        public string? CustomerName { get; set; }
        public string? CustomerAddress { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
    }
}
