using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BorrowManagement.Models
{
    public class BookMaster
    {
        [Key]
        public int BookId { get; set; }
        [Required]
        public string BookName { get; set; } = string.Empty;
        public int BookCount { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal BookPrice { get; set; }
    }
}
