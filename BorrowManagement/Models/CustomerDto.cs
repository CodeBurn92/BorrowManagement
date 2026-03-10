using System.ComponentModel.DataAnnotations;

namespace BorrowManagement.Models
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerAddress { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
    }
}
