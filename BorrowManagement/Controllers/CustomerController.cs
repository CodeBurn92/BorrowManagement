using BorrowManagement.Interface;
using BorrowManagement.Migration;
using BorrowManagement.Models;
using BorrowManagement.Service;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        public IActionResult CustomerUI()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SaveCustomerData([FromBody] CustomerDto customer)
        {
            try
            {
                var response = await _customerService.ISaveCustomerData(customer);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }
    }
}
