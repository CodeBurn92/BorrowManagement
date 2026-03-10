using BorrowManagement.Models;

namespace BorrowManagement.Interface
{
    public interface IBorrowService
    {
        Task<ReturnMessage> ReturnBook(int? UserId, int? BookId,bool? ReturnCheck);

        Task<IEnumerable<dynamic>> GetCustomerData();

        Task<IEnumerable<dynamic>> GetBookData();
    }
}