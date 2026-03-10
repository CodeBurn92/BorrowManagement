using System.Data;
using BorrowManagement.Interface;
using BorrowManagement.Migration;
using BorrowManagement.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BorrowManagement.Repository
{
    public class BorrowRepo : IBorrowRepo
    {
        public readonly EfMigration EfMigration_;
        public BorrowRepo(EfMigration EfMigration)
        {
            EfMigration_ = EfMigration;
        }
        public async Task<ReturnMessage> ReturnBook(int? UserId, int? BookId, bool? ReturnCheck)
        {
            if (!UserId.HasValue && !BookId.HasValue && !ReturnCheck.HasValue)
            {
                return new ReturnMessage();
            }
            string SpName = "Exec Sp_CheckReturnBook @ReturnCheckId,@CustomerId,@BookId,@ReturnStatus OUTPUT,@ReturnMessage OUTPUT,@GetPenaltyAmount OUTPUT,@BuyDateTime OUTPUT";
            var SqlParameter = new[]
            {
                new SqlParameter("@ReturnCheckId", SqlDbType.Int)
                {
                    Value = (bool)ReturnCheck ? 1 :0
                },
                new SqlParameter("@CustomerId", SqlDbType.Int)
                {
                    Value = UserId
                },
                new SqlParameter("@BookId", SqlDbType.Int)
                {
                    Value = BookId
                },
                new SqlParameter("@ReturnStatus", SqlDbType.Int)
                {
                    Value = ParameterDirection.Output
                },
                new SqlParameter("@ReturnMessage", SqlDbType.NVarChar)
                {
                    Direction = ParameterDirection.Output
                },
                new SqlParameter("@GetPenaltyAmount", SqlDbType.Decimal)
                {
                    Precision = 18,
                    Scale = 2,
                    Direction = ParameterDirection.Output
                },
                new SqlParameter("@BuyDateTime", SqlDbType.DateTime)
                {
                    Value = ParameterDirection.Output
                }
            };
            await EfMigration_.Database.ExecuteSqlRawAsync(SpName, SqlParameter);

            var ReturnMessage = new ReturnMessage()
            {
                ReturnStatus = SqlParameter[3].Value != DBNull.Value ? (int)SqlParameter[3].Value : 0,
                Message = SqlParameter[4].Value != DBNull.Value ? (string?)SqlParameter[4].Value : "",
                PayOrPenaltyMoney = SqlParameter[5].Value != DBNull.Value ? (decimal)SqlParameter[5].Value : 0,
                BuyDateTime = SqlParameter[6].Value != DBNull.Value ? (DateTime?)SqlParameter[6].Value : null
            };
            if (ReturnMessage.ReturnStatus == 1 && ReturnMessage.BuyDateTime.HasValue)
            {
                DateTime BuyDate = (DateTime)ReturnMessage.BuyDateTime;
                DateTime AddExtraDays = BuyDate.AddDays(14);
                DateTime ReturnDate = DateTime.Now;
                if (AddExtraDays > ReturnDate)
                {
                    int ExtraDays = (BuyDate - ReturnDate).Days;
                    ReturnMessage.PayOrPenaltyMoney = 100 * ExtraDays;
                }
                return ReturnMessage;
            }
            else
            {
                return new ReturnMessage() { ReturnStatus = ReturnMessage.ReturnStatus, Message = ReturnMessage.Message };
            }
        }

        public async Task<IEnumerable<dynamic>> GetCustomerData()
        {
            var CustomerListData = await EfMigration_.CustomerMaster.Select(row => new
            {
                row.CustomerId,
                row.CustomerName
            }).ToListAsync();
            return CustomerListData;
        }

        public async Task<IEnumerable<dynamic>> GetBookData()
        {
            var BookListData = await EfMigration_.BookMaster.Select(x => new
            {
                x.BookId,
                x.BookName
            }).ToListAsync();
            return BookListData;
        }
    }
}