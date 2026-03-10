using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BorrowManagement.Models
{
    public class BorrowMaster
    {
        [Key]
        public int BorrowId { get; set; }
        public int CustomerId { get; set; }
        public int BookId { get; set; }
        public DateTime BuyDate { get; set; }
        public DateTime ReturnDate { get; set; }
        [Column(TypeName = "Decimal(18,2)")]
        public decimal Paymoney { get; set; }
        [Column(TypeName ="Decimal(18,2)")]
        public decimal PendingMoney { get; set; }
    }
}