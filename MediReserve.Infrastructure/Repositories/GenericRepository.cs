using MediReserve.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediReserve.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly DbContext _ctx;
    private readonly DbSet<T> _set;

    public GenericRepository(DbContext ctx)
    {
        _ctx = ctx;
        _set = _ctx.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

    // Devuelve un IQueryable<T> para permitir filtros y ordenamiento a nivel de servicio/controlador
    public IQueryable<T> GetAll() => _set.AsQueryable();

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    // Guarda los cambios en el DbContext (normalmente llamado solo desde UnitOfWork)
    public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();
}