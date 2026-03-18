using BorrowManagement.Interface;
using BorrowManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }
        public IActionResult BookUI()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveBookData([FromBody] BookDto bookDto)
        {
            try
            {
                var response = await _bookService.SaveBook(bookDto);
                return Ok(response);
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
