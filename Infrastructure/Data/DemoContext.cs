using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class DemoContext : DbContext
    {
        public DemoContext(DbContextOptions<DemoContext> options) : base(options) { }

        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Dealer> Dealers => Set<Dealer>();
        public DbSet<CarType> CarTypes => Set<CarType>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<FavoriteCar> FavoriteCars => Set<FavoriteCar>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DemoContext).Assembly);
        }
    }
}
