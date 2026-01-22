using System.Linq.Expressions;
using Ulgen.Core.Domain.Entities.Common;
namespace Ulgen.Core.Domain.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        IQueryable<T> GetAll(bool tracking = true);
        IQueryable<T> GetWhere(Expression<Func<T, bool>> method, bool tracking = true);
        Task<T> GetSingleAsync(Expression<Func<T, bool>> method, bool tracking = true);
        Task<T> GetByIdAsync(Guid id, bool tracking = true);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<bool> AddAsync(T model);
        Task<bool> AddRangeAsync(List<T> datas);
        bool Remove(T model);
        bool Update(T model);
        Task<int> SaveAsync();
    }
}