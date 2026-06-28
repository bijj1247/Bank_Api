using Bank_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Bank_API.Data
{
    public class BankApiContext : DbContext
    {
        public BankApiContext(DbContextOptions<BankApiContext> options) : base(options)
        {
        }

        // ─── DbSets (one per entity = one table in DB) ───────────────────────
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        // Passbook is [NotMapped] — no DbSet needed
    }
}
