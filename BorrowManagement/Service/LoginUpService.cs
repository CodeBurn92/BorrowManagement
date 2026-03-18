using BorrowManagement.Interface;
using BorrowManagement.Models;

namespace BorrowManagement.Service
{
    public class LoginUpService : ILoginUpService
    {
        public readonly ILoginUpRepo LoginRepo_;
        public LoginUpService(ILoginUpRepo LoginRepo)
        {
            LoginRepo_ = LoginRepo;
        }

        public async Task<ServiceRepose<LoginUpDto>> LoginService(LoginUpDto LoginDto)
        {
            var Response = new ServiceRepose<LoginUpDto>();
            Response = await LoginRepo_.LoginUpRepo(LoginDto);
            return Response;
        }
    }
}
