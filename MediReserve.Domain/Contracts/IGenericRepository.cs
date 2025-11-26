using System.Linq;
using System.Threading.Tasks;

namespace MediReserve.Domain.Contracts;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    IQueryable<T> GetAll();
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    // Este método se llamará indirectamente a través del UnitOfWork
    Task<int> SaveChangesAsync();
}