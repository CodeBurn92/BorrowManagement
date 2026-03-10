using BorrowManagement.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class BorrowController : Controller
    {
        public readonly IBorrowService Borrowservice_;
        public BorrowController(IBorrowService BorrowService)
        {
            Borrowservice_ = BorrowService;
        }
        public IActionResult BorrowUI()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CheckReturnBook(int CustomerId, int BookId, bool CheckId)
        {
            try
            {
                var ReturnResponse = await Borrowservice_.ReturnBook(CustomerId, BookId, CheckId);
                return Ok(ReturnResponse);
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
                var Response = await Borrowservice_.GetCustomerData();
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
                var Response = await Borrowservice_.GetBookData();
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