using BorrowManagement.Interface;
using BorrowManagement.Migration;
using BorrowManagement.Models;
using BorrowManagement.Service;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class CustomerController : Controller
    {
        public readonly ICustomerService CustomerService_;
        public CustomerController(ICustomerService CustomerServices)
        {
            CustomerService_ = CustomerServices;
        }
        public IActionResult CustomerUI()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SaveCustomerData([FromBody]CustomerDto Customer)
        {
            try
            {
                var Reponse = await CustomerService_.ISaveCustomerData(Customer);
                return Ok(new
                {
                    Success = true,
                    Reponse = Response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    Status = 405
                });
            }
        }
    }
}
