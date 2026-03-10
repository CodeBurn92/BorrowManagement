using BorrowManagement.Models;

namespace BorrowManagement.Interface
{
    public interface IBookRepo
    {
        Task<int> SaveBook(BookDto Book);
    }
}