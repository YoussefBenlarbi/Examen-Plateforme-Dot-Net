using Microsoft.EntityFrameworkCore;

namespace isgasoir
{
    public class BaseRepository<T, K> : IBaseRepository<T, K> where T : class
    {
        public readonly ApplicationContext _applicationContext;
        public readonly DbSet<T> _entities;
        public BaseRepository(ApplicationContext applicationContext)
        {
            _applicationContext = applicationContext;
            _entities= _applicationContext.Set<T>();
           
        }
        public T add(T entity)
        {
           _entities.Add(entity);
            return entity;
        }

        public List<T> findAll()
        {
           return  _entities.ToList();
        }

        public IEnumerable<T> findByCretiria(System.Linq.Expressions.Expression<Func<T, bool>> critiria)
        {
           return  _entities.Where(critiria.Compile());

        }

        public T? findById(K key)
        {
            return _entities.Find(key);
        }

        public void remove(T entity)
        {
            _entities.Remove(entity);
        }

        public T update(T entity)
        {
            throw new NotImplementedException();
        }

        // Async methods implementation
        public async Task<T> AddAsync(T entity)
        {
            await _entities.AddAsync(entity);
            return entity;
        }

        public async Task<T?> GetByIdAsync(K key)
        {
            return await _entities.FindAsync(key);
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _entities.ToListAsync();
        }

       public  IQueryable<T> Query => _entities;

    }
}
