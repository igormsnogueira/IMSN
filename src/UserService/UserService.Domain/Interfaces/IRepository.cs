using System.Linq.Expressions;

namespace UserService.Domain.Interfaces;

public interface IRepository<T> where T: class
{
    Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null, bool tracked = false); 
    Task<T> GetAsync(Expression<Func<T,bool>> filter, string? includeProperties = null, bool tracked = false);
    Task AddAsync(T entity);
    //void Update(T entity); //optional, sometimes we don't want all repositories with the ability to update the whole entity, so we keep the implementation of Update based on their individual Repositories
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities); 
}
