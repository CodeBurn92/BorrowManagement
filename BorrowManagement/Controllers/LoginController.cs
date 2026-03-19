using AutoMapper;
using BorrowManagement.Interface;
using BorrowManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace BorrowManagement.Controllers
{
    public class LoginController : Controller
    {
        public readonly ILoginUpService LoginService_;
        public LoginController(ILoginUpService LoginService)
        {
            LoginService_ = LoginService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp([FromBody] LoginUpDto LoginDto)
        {
            if (LoginDto is null)
                return NotFound("No Data Found");
            var Data = LoginService_.LoginService(LoginDto);
            return Ok(Data);

        }
    }
}