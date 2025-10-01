using Locations.DBContext;
using Locations.Models;
using Locations.Models.DTO;
using PharmaSearchDashBoard.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Locations.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {

        #region Members

        readonly LocationsDBContext _context;

        #endregion

        #region Constructor

        public Repository(LocationsDBContext context)
        {
            _context = context;
        }

        #endregion

        #region Public Members

        public IQueryable<TEntity> Table => _context.Set<TEntity>();

        #endregion

        #region Select Methods

        public virtual async Task<bool> Any(Expression<Func<TEntity, bool>> predicate)
        {
            return await _context.Set<TEntity>().AnyAsync(predicate);
        }
        public virtual async Task<TEntity> Get(object id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }
        public virtual async Task<IPagedList<TEntity>> Get(Expression<Func<TEntity, object>> sort, int skip, int take, bool ascending)
        {
            return await Get(null, sort, skip, take, ascending);
        }
        public virtual async Task<IPagedList<TEntity>> Get(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, object>> sort, int skip, int take, bool ascending)
        {
            var query = _context.Set<TEntity>().AsQueryable();
            if (predicate != null)
                query = query.Where(predicate);
            int totalCount = query.Count();
            int totalPages = totalCount / take;
            if (totalCount % take > 0)
                totalPages++;
            var pagedList = new PagedList<TEntity>(new List<TEntity>(), 0, 0);
            if (sort == null)
            {
                if (ascending)
                    pagedList = new PagedList<TEntity>(await query.OrderBy(x => x.Id).Skip(skip).Take(take).ToListAsync(), totalCount, totalPages);
                else
                    pagedList = new PagedList<TEntity>(await query.OrderByDescending(x => x.Id).Skip(skip).Take(take).ToListAsync(), totalCount, totalPages);
            }
            else
            {
                if (ascending)
                    pagedList = new PagedList<TEntity>(await query.OrderBy(sort).Skip(skip).Take(take).ToListAsync(), totalCount, totalPages);
                else
                    pagedList = new PagedList<TEntity>(await query.OrderByDescending(sort).Skip(skip).Take(take).ToListAsync(), totalCount, totalPages);
            }
            return pagedList;
        }
        public virtual async Task<IEnumerable<TEntity>> GetAll()
        {
            return await _context.Set<TEntity>().ToListAsync();
        }
        public virtual async Task<IEnumerable<TEntity>> GetQuery(Expression<Func<TEntity, bool>> predicate)
        {
            return await _context.Set<TEntity>().Where(predicate).ToListAsync();
        }

        #endregion

        #region Data Operations

        public virtual async Task Add(TEntity entity)
        {
            await Task.Run(() => _context.Set<TEntity>().Add(entity));
        }
        public virtual async Task AddRange(IEnumerable<TEntity> entities)
        {
            await Task.Run(() => _context.Set<TEntity>().AddRange(entities));
        }
        public virtual async Task Update(TEntity entity, object key)
        {
            await Task.Run(() =>
            {
                _context.Set<TEntity>().Attach(entity);
                _context.Entry(entity).State = EntityState.Modified;
            });
        }
        public virtual async Task Remove(TEntity entity)
        {
            await Task.Run(() => _context.Set<TEntity>().Remove(entity));
        }
        public virtual async Task RemoveRange(IEnumerable<TEntity> entities)
        {
            await Task.Run(() => _context.Set<TEntity>().RemoveRange(entities));
        }

        #endregion

    }
}
