namespace BorrowManagement.Models
{
    public class ReturnMessage
    {
        public int ReturnStatus { get; set; }
        public string? Message { get; set; }
        public decimal PayOrPenaltyMoney { get; set; }
        public DateTime? BuyDateTime { get; set; }
    }
}