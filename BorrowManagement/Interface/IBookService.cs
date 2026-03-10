using BorrowManagement.Models;

namespace BorrowManagement.Interface
{
    public interface IBookService
    {
        Task<int> SaveBook(BookDto Book);
    }
}
