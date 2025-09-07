using BasarSoftIntern.Entity;
using System;
using System.Threading.Tasks;

namespace BasarSoftIntern.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IPointRepository Points { get; }
        Task<int> CompleteAsync();
    }
}