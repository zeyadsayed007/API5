using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DemoContext _context;

        public UnitOfWork(DemoContext context)
        {
            _context = context;
        }

        public IGenericRepository<Car> Cars => new GenericRepository<Car>(_context);
        public IGenericRepository<Dealer> Dealers => new GenericRepository<Dealer>(_context);
        public IGenericRepository<CarType> CarTypes => new GenericRepository<CarType>(_context);
        public IGenericRepository<Customer> Customers => new GenericRepository<Customer>(_context);
        public IGenericRepository<Order> Orders => new GenericRepository<Order>(_context);
        public IGenericRepository<AppUser> Users => new GenericRepository<AppUser>(_context);
        public IGenericRepository<FavoriteCar> FavoriteCars => new GenericRepository<FavoriteCar>(_context);

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
