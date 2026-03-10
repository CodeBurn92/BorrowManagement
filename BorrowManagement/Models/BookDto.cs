namespace BorrowManagement.Models
{
    public class BookDto
    {
        public int BookId { get; set; } = 0;
        public string BookName { get; set; } = string.Empty;
        public int BookCount { get; set; }
        public decimal BookPrice { get; set; }
    }
}