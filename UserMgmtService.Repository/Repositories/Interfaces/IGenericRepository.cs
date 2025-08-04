using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UserMgmtService.Repository.DB;

namespace UserMgmtService.Repository.Repositories.Interfaces;

public interface IGenericRepository<T> where T : class
{
    AppDbContext GetContext();
    DbSet<T> GetDBSet();

    Task<T?> GetByIdAsync(object id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> FindBy(Expression<Func<T, bool>> predicate); 

    Task AddAsync(T entity);
    Task AddRangeAsync(IEnumerable<T> entities);

    void Update(T entity);

    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);

    Task<int> SaveChangesAsync();
    void DetachAllEntities();
}
