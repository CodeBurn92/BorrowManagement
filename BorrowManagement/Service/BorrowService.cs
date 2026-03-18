using BorrowManagement.Interface;
using BorrowManagement.Models;

namespace BorrowManagement.Service
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepo _borrowRepo;

        public BorrowService(IBorrowRepo borrowRepo)
        {
            _borrowRepo = borrowRepo;
        }

        public async Task<ReturnMessage> ReturnBook(int? userId, int? bookId, bool? returnCheck)
        {
            return await _borrowRepo.ReturnBook(userId, bookId, returnCheck);
        }

        public async Task<IEnumerable<dynamic>> GetCustomerData()
        {
            return await _borrowRepo.GetCustomerData();
        }

        public async Task<IEnumerable<dynamic>> GetBookData()
        {
            return await _borrowRepo.GetBookData();
        }
    }
}