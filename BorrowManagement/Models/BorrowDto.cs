namespace BorrowManagement.Models
{
    public class BorrowDto
    {
        public int BorrowId { get; set; } = 0;
        public int CustomerId { get; set; }
        public int BookId { get; set; }
        public DateTime BuyDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal Paymoney { get; set; }
        public decimal PendingMoney { get; set; }
    }
}