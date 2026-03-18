using BorrowManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace BorrowManagement.Migration
{
    public class EfMigration:DbContext
    {
        public EfMigration(DbContextOptions<EfMigration> option) : base(option)
        {

        }
        public DbSet<CustomerModel> CustomerMaster { get; set; }
        public DbSet<BookMaster> BookMaster { get; set; }
        public DbSet<BorrowMaster> BorrowMaster { get; set; }
        public DbSet<LoginUpModel> LoginUp { get; set; }
    }
}
