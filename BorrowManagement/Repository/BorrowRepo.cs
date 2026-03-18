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
        private readonly EfMigration _dbContext;

        public BorrowRepo(EfMigration dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ReturnMessage> ReturnBook(int? userId, int? bookId, bool? returnCheck)
        {
            if (!userId.HasValue || !bookId.HasValue || !returnCheck.HasValue)
            {
                throw new ArgumentException("CustomerId, BookId and ReturnCheck are required.");
            }

            const string spName = "Exec Sp_CheckReturnBook @ReturnCheckId,@CustomerId,@BookId,@ReturnStatus OUTPUT,@ReturnMessage OUTPUT,@GetPenaltyAmount OUTPUT,@BuyDateTime OUTPUT";

            var sqlParameters = new[]
            {
                new SqlParameter("@ReturnCheckId", SqlDbType.Int)
                {
                    Value = returnCheck.Value ? 1 : 0
                },
                new SqlParameter("@CustomerId", SqlDbType.Int)
                {
                    Value = userId
                },
                new SqlParameter("@BookId", SqlDbType.Int)
                {
                    Value = bookId
                },
                new SqlParameter("@ReturnStatus", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                },
                new SqlParameter("@ReturnMessage", SqlDbType.NVarChar, 500)
                {
                    Size = 500,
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
                    Direction = ParameterDirection.Output
                }
            };

            await _dbContext.Database.ExecuteSqlRawAsync(spName, sqlParameters);

            var result = new ReturnMessage
            {
                ReturnStatus = sqlParameters[3].Value != DBNull.Value ? (int)sqlParameters[3].Value : 0,
                Message = sqlParameters[4].Value != DBNull.Value ? (string?)sqlParameters[4].Value : string.Empty,
                PayOrPenaltyMoney = sqlParameters[5].Value != DBNull.Value ? (decimal)sqlParameters[5].Value : 0,
                BuyDateTime = sqlParameters[6].Value != DBNull.Value ? (DateTime?)sqlParameters[6].Value : null
            };

            if (result.ReturnStatus == 1 && result.BuyDateTime.HasValue)
            {
                var borrowDate = result.BuyDateTime.Value;
                var dueDate = borrowDate.AddDays(14);
                var returnDate = DateTime.Now;

                if (returnDate > dueDate)
                {
                    var extraDays = (returnDate - dueDate).Days;
                    result.PayOrPenaltyMoney = 100 * extraDays;
                }

                return result;
            }

            return new ReturnMessage
            {
                ReturnStatus = result.ReturnStatus,
                Message = result.Message
            };
        }

        public async Task<IEnumerable<dynamic>> GetCustomerData()
        {
            var CustomerListData = await _dbContext.CustomerMaster.Select(row => new
            {
                row.CustomerId,
                row.CustomerName
            }).ToListAsync();
            return CustomerListData;
        }

        public async Task<IEnumerable<dynamic>> GetBookData()
        {
            var BookListData = await _dbContext.BookMaster.Select(x => new
            {
                x.BookId,
                x.BookName
            }).ToListAsync();
            return BookListData;
        }
    }
}