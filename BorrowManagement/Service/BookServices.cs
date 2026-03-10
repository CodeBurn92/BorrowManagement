using BorrowManagement.Interface;
using BorrowManagement.Models;

namespace BorrowManagement.Service
{
    public class BookServices:IBookService
    {
        public readonly IBookRepo BookRepo_;
        public BookServices(IBookRepo BookRepo)
        {
            BookRepo_ = BookRepo;
        }

        public async Task<int> SaveBook(BookDto Book)
        {
            var response = await BookRepo_.SaveBook(Book);
            return response;
        }
    }
}
