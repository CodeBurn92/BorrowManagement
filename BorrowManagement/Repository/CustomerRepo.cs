using System.Data;
using BorrowManagement.Interface;
using BorrowManagement.Migration;
using BorrowManagement.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BorrowManagement.Repository
{
    public class CustomerRepo : ICustomerRepo
    {
        public readonly EfMigration Migration_;
        public CustomerRepo(EfMigration Migration)
        {
            Migration_ = Migration;
        }
        public async Task<int> ICustomerSave(CustomerDto Customer)
        {
            if (Customer is null)
            {
                throw new ArgumentNullException(nameof(Customer));
            }
            string SpName = "Exec Sp_SaveUpdateCustomerMaster @CustomerId,@CustomerName,@CustomerAddress,@MobileNo,@Email";
            var SqlParameter = new[]
                {
                    new SqlParameter("@CustomerId", SqlDbType.Int)
                    {
                        Value = Customer.CustomerId
                    },
                    new SqlParameter("@CustomerName", SqlDbType.NVarChar)
                    {
                        Value = (object?)Customer.CustomerName ?? DBNull.Value
                    },
                    new SqlParameter("@CustomerAddress", SqlDbType.NVarChar)
                    {
                        Value = (object?)Customer.CustomerAddress ?? DBNull.Value
                    },
                    new SqlParameter("@MobileNo", SqlDbType.NVarChar)
                    {
                        Value = (object?)Customer.MobileNo ?? DBNull.Value
                    },
                    new SqlParameter("@Email", SqlDbType.NVarChar)
                    {
                        Value = (object?)Customer.Email ?? DBNull.Value
                    }
                };
            var response = await Migration_.Database.ExecuteSqlRawAsync(SpName, SqlParameter);
            return response;
        }
    }
}
