using BorrowManagement.Interface;
using BorrowManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class BookController : Controller
    {
        public readonly IBookService BookService_;
        public BookController(IBookService Bookservice)
        {
            BookService_ = Bookservice;
        }
        public IActionResult BookUI()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveBookData([FromBody] BookDto BookDto)
        {
            try
            {
                var response = await BookService_.SaveBook(BookDto);
                return Ok(new
                {
                    Success = true,
                    Message = "Data Save SuccessFully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = true,
                    Message = ex.Message
                });
            }
        }
    }
}
