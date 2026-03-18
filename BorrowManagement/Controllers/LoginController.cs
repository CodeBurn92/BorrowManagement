using AutoMapper;
using BorrowManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp([FromBody] LoginUpDto LoginDto)
        {
            if (LoginDto is null)
                return NotFound("No Data Found");
            return Ok();

        }
    }
}