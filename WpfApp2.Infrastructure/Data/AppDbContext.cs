using System.Data.Entity;
using WpfApp2.Domain.Entities;
using WpfApp2.Infrastructure.Data.Configurations;

namespace WpfApp2.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=CompanyManagementDB")
        {
            // Disable database initialization - we're using an existing database
            Database.SetInitializer<AppDbContext>(null);
            
            // Set command timeout to 30 seconds
            this.Database.CommandTimeout = 30;
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Apply entity configurations
            modelBuilder.Configurations.Add(new CompanyConfiguration());
            modelBuilder.Configurations.Add(new UserConfiguration());
            modelBuilder.Configurations.Add(new AccountConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
