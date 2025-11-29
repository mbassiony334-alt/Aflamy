using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace Aflamy.Data
{
    public class Reposatory<T> : IRepo<T> where T : class
    
   {
        private readonly CinemaContext _Db;
        private readonly DbSet<T> _genaric;
        public Reposatory(CinemaContext Db)
        {
            _Db = Db;
            _genaric = _Db.Set<T>();
        }
        public async Task Create( T entity,CancellationToken CTokent=default)
        {
            await _genaric.AddAsync(entity,CTokent);
        }

        //public void Delete(T entity)
        //{
        //    _Db.Remove(entity);
        //}

        public void Delete(Task<T> entity)
        {
            _Db.Remove(entity);
        }

        public  async Task < IEnumerable<T> >  GetAll(Expression<Func<T, bool>> ? expression =null
            , CancellationToken CTokent = default
            ,bool tracked=true)
        {
            var query = _genaric.AsQueryable();
           if (expression != null)
            {
                query = query.Where(expression);
                    
            }
           if(!tracked)
            {
                query = query.AsNoTracking();
            }

            return await query.ToListAsync(CTokent);
        }

        public async Task<T?> GetOne(Expression<Func<T, bool>>? expression = null, bool tracked = true,
            CancellationToken CTokent = default)
        {
            var result = await GetAll(expression, CTokent, tracked);
            return result.FirstOrDefault();
        }

        public void Update(T entity)
        {
           _genaric.Update(entity);
        }
    }
}
