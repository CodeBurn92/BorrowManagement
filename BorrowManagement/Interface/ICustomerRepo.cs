using BorrowManagement.Models;

namespace BorrowManagement.Interface
{
    public interface ICustomerRepo
    {
        Task<int> ICustomerSave(CustomerDto Customer);
    }
}
