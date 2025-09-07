using BasarSoftIntern.Core.Interfaces;
using BasarSoftIntern.Data;
using System;
using System.Threading.Tasks;

namespace BasarSoftIntern.Core.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IPointRepository Points { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Points = new PointRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}