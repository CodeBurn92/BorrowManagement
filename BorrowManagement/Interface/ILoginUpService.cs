using BorrowManagement.Models;

namespace BorrowManagement.Interface
{
    public interface ILoginUpService
    {
        Task<ServiceRepose<LoginUpDto>> LoginService(LoginUpDto LoginUp);
    }
}
