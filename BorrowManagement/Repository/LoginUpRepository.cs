using AutoMapper;
using BorrowManagement.Interface;
using BorrowManagement.Migration;
using BorrowManagement.Models;

namespace BorrowManagement.Repository
{
    public class LoginUpRepository : ILoginUpRepo
    {
        public readonly EfMigration Migration_;
        public readonly IMapper IMapper_;
        public LoginUpRepository(EfMigration Migration,IMapper IMapper)
        {
            Migration_ = Migration;
            IMapper_ = IMapper;
        }
        public async Task<ServiceRepose<LoginUpDto>> LoginUpRepo(LoginUpDto LoginDto)
        {
            try
            {
                if (LoginDto == null)
                {
                    return new ServiceRepose<LoginUpDto>
                    {
                        Success = false,
                        ResponseMessage = "Data Was Not Found"
                    };
                }
                var LoginToDto = IMapper_.Map<LoginUpModel>(LoginDto);
                Migration_.LoginUp.Add(LoginToDto);
                await Migration_.SaveChangesAsync();
                return new ServiceRepose<LoginUpDto>
                {
                    Data = LoginDto,
                    Success = true,
                    ResponseMessage = "Data Save SuccessFully"
                };
            }catch(Exception ex)
            {
                return new ServiceRepose<LoginUpDto>
                {
                    Success = false,
                    ResponseMessage = ex.Message
                };
            }
        }
    }
}
