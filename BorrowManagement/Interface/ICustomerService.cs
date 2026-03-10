using BorrowManagement.Models;

namespace BorrowManagement.Interface
{
    public interface ICustomerService
    {
        Task<int> ISaveCustomerData(CustomerDto Customer);
    }
}
