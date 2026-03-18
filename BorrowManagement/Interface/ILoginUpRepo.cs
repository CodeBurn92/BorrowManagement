using BorrowManagement.Models;

namespace BorrowManagement.Interface
{
    public interface ILoginUpRepo
    {
        Task<ServiceRepose<LoginUpDto>> LoginUpRepo(LoginUpDto LoginUp);
    }
}
