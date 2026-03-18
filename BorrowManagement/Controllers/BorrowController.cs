using BorrowManagement.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IBorrowService _borrowService;

        public BorrowController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }
        public IActionResult BorrowUI()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CheckReturnBook(int customerId, int bookId, bool checkId)
        {
            try
            {
                var returnResponse = await _borrowService.ReturnBook(customerId, bookId, checkId);
                return Ok(returnResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    Status = 404
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerData()
        {
            try
            {
                var Response = await _borrowService.GetCustomerData();
                return Ok(Response);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBookData()
        {
            try
            {
                var Response = await _borrowService.GetBookData();
                return Ok(Response);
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