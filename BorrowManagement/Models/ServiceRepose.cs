using System.Globalization;

namespace BorrowManagement.Models
{
    public class ServiceRepose<T>
    {
        public T Data { get; set; }
        public string ResponseMessage { get; set; }
        public bool Success { get; set; }
    }
}
