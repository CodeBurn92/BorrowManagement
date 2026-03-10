using BorrowManagement.Interface;
using BorrowManagement.Models;

namespace BorrowManagement.Service
{
    public class BorrowService : IBorrowService
    {
        public readonly IBorrowRepo BorrowRepo_;
        public BorrowService(IBorrowRepo BorrowRepo)
        {
            BorrowRepo_ = BorrowRepo;
        }
        public async Task<ReturnMessage> ReturnBook(int? UserId, int? BookId, bool? ReturnCheck)
        {
            var Reponse = await BorrowRepo_.ReturnBook(UserId, BookId, ReturnCheck);
            return Reponse;
        }

        public async Task<IEnumerable<dynamic>> GetCustomerData()
        {
            return await BorrowRepo_.GetCustomerData();
        }

        public async Task<IEnumerable<dynamic>> GetBookData()
        {
            return await BorrowRepo_.GetBookData();
        }
    }
}