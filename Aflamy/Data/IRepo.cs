using System.Linq.Expressions;

namespace Aflamy.Data
{
    public interface IRepo <T> where T : class
    {
        // CRUD OPERATIONS

        //Create
        Task Create(T entity, CancellationToken CTokent = default);
        //Delete
        void Delete(Task <T> entity);
        //Update
        void Update(T entity);

        //Read all
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>>? expression = null
             , CancellationToken CTokent = default
             , bool tracked = true);
        //Read by id
        Task<T?> GetOne(Expression<Func<T, bool>>? expression = null, bool tracked = true,
             CancellationToken CTokent = default);



    }
}
