using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UserService.Domain.Interfaces;

namespace UserService.Infrastructure.Persistence
{
    public class Repository<T> : IRepository<T> where T: class 
    {
        private readonly ApplicationDbContext _db; 
        internal DbSet<T> dbSet; 
        public Repository(ApplicationDbContext db) 
        {
            _db = db;
            this.dbSet = _db.Set<T>(); 
        }

        public async Task AddAsync(T entity)
        {
            await dbSet.AddAsync(entity); 
        }

        /* 
            filter is a parameter that receives an lambda function to filter the data. Ex: x => x.Id == 3 
            includeProperties will be a string that has a list of properties, split by comma ",", each representing an entity that has a relationship to the current entity, so we can load it together. ps: the name provided must corresponds to the Property name set in the entity
            tracked is to define if EF should track automatically the entity being retrieved or not 
        */
        public async Task<T> GetAsync(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = false)
        {
            IQueryable<T> query = dbSet; 
            if (!tracked)
            {
                query = dbSet.AsNoTracking();
            }

            query = query.Where(filter);
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var prop in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(prop); 
                }

            }
            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null, bool tracked = false) 
        {
            IQueryable<T> query = dbSet;

            if (!tracked)
            {
                query = dbSet.AsNoTracking();
            }


            if (filter != null)
            {
                query = query.Where(filter);
            }
            
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var prop in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(prop);
                }

            }
            return await query.ToListAsync();
        }

        public void Remove(T entity)
        {
            dbSet.Remove(entity);
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            dbSet.RemoveRange(entities);
        }
    }
}