using BorrowManagement.Interface;
using BorrowManagement.Models;

namespace BorrowManagement.Service
{
    public class CustomerServices:ICustomerService
    {
        public readonly ICustomerRepo CustomerRepo_;
        public CustomerServices(ICustomerRepo CustomerRepo)
        {
            CustomerRepo_ = CustomerRepo;
        }
        public async Task<int> ISaveCustomerData(CustomerDto Customer)
        {
            return await CustomerRepo_.ICustomerSave(Customer);
        }
    }
}
