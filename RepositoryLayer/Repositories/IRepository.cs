using DomainLayer.Model.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories
{
    public interface IRepository<TModel> where TModel : BaseModel
    {
        Task<IEnumerable<TModel>> GetAllAsync(Expression<Func<TModel, bool>> predicate = null, Func<IQueryable<TModel>, IQueryable<TModel>> include = null);
        Task<TModel?> GetByIdAsync(Guid id);
        Task<TModel> CreateAsync(TModel model);
        Task<TModel> FindAsync(Expression<Func<TModel, bool>> predicate, Func<IQueryable<TModel>, IQueryable<TModel>> include = null);
        Task<List<TModel>> FindsAsync<V>(Expression<Func<TModel, bool>> predicate, Expression<Func<TModel, V>> include = null);
        void Update(TModel model);
        void Delete(TModel model);

    }

}
