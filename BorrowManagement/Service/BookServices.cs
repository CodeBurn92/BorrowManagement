using BorrowManagement.Interface;
using BorrowManagement.Models;

namespace BorrowManagement.Service
{
    public class BookServices:IBookService
    {
        private readonly IBookRepo _bookRepo;

        public BookServices(IBookRepo bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public async Task<int> SaveBook(BookDto book)
        {
            return await _bookRepo.SaveBook(book);
        }
    }
}
