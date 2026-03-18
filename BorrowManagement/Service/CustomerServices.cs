using BorrowManagement.Interface;
using BorrowManagement.Models;

namespace BorrowManagement.Service
{
    public class CustomerServices:ICustomerService
    {
        private readonly ICustomerRepo _customerRepo;

        public CustomerServices(ICustomerRepo customerRepo)
        {
            _customerRepo = customerRepo;
        }
        public async Task<int> ISaveCustomerData(CustomerDto customer)
        {
            return await _customerRepo.ICustomerSave(customer);
        }
    }
}
