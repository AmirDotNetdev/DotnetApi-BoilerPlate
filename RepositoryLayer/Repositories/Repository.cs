using DomainLayer.Model.Base;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories
{
    public class Repository<TModel> : IRepository<TModel> where TModel : BaseModel
    {
        private readonly ApplicationDbContext _context;
        private readonly Microsoft.EntityFrameworkCore.DbSet<TModel> _dbSet;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TModel>();
        }
        public async Task<IEnumerable<TModel>> GetAllAsync(Expression<Func<TModel, bool>> predicate = null, Func<IQueryable<TModel>, IQueryable<TModel>> include = null)
        {
            IQueryable<TModel> query = _dbSet.Where(a => !a.isDeleted);
            if (predicate is not null)
            {
                query = query.Where(predicate);
            }
            if (include is not null)
            {
                query = include(query);
            }


            return await query.ToListAsync();

        }
        public async Task<TModel?> GetByIdAsync(Guid id)
        {

            return await _dbSet.Where(a => !a.isDeleted).FirstOrDefaultAsync(a => a.Id == id);
        }
        public async Task<TModel> FindAsync(Expression<Func<TModel, bool>> predicate, Func<IQueryable<TModel>, IQueryable<TModel>> include)
        {
            IQueryable<TModel> query = _dbSet;

            if (include != null)
                query = include(query);

            return await query.Where(s => !s.isDeleted).FirstOrDefaultAsync(predicate);


        }
        public async Task<List<TModel>> FindsAsync<V>(Expression<Func<TModel, bool>> predicate, Expression<Func<TModel, V>> Include = null)
        {
            return await _dbSet.Where(a => !a.isDeleted).Where(predicate).Include(Include).ToListAsync();
        }
        public async Task<TModel> CreateAsync(TModel model)
        {
            await _dbSet.AddAsync(model);
            return model;
        }
        public void Update(TModel model)
        {
            model.UpdatedDate = DateTime.UtcNow;
            _dbSet.Update(model);
        }

        public void Delete(TModel model)
        {
            model.DeletedDate = DateTime.Now;
            model.isDeleted = true;
            _dbSet.Update(model);
        }


    }
}
