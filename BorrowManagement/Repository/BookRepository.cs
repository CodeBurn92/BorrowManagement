using System.Data;
using BorrowManagement.Interface;
using BorrowManagement.Migration;
using BorrowManagement.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BorrowManagement.Repository
{
    public class BookRepository:IBookRepo
    {
        public readonly EfMigration EfMigration_;
        public BookRepository(EfMigration EfMigration)
        {
            EfMigration_ = EfMigration;
        }

        public async Task<int> SaveBook(BookDto Books)
        {
            if(Books == null)
            {
                throw new ArgumentNullException(nameof(Books));
            }
            string ExecSp = "Exec Sp_SaveBook @BookId,@BookName,@BookCount,@BookPrice";
            var SqlParameter = new[]
            {
                new SqlParameter("@BookId", SqlDbType.Int)
                {
                    Value = Books.BookId
                },
                new SqlParameter("@BookName", SqlDbType.NVarChar)
                {
                    Value = (object?)Books.BookName ?? DBNull.Value
                },
                new SqlParameter("@BookCount", SqlDbType.Int)
                {
                    Value = Books.BookCount
                },
                new SqlParameter("@BookPrice", SqlDbType.Decimal)
                {
                    Precision = 18,
                    Scale = 2,
                    Value = Books.BookPrice
                }
            };
            var response = await EfMigration_.Database.ExecuteSqlRawAsync(ExecSp, SqlParameter);
            return response;
        }
    }
}