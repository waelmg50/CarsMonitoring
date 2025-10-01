using Locations.Models;
using Locations.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Locations.Services.Interfaces
{
    public interface IBaseServiceInterface<TEntity> where TEntity : BaseEntity
    {

        #region Select Methods

        Task<TEntity> Get(object id);
        Task<IEnumerable<TEntity>> GetAll();
        Task<bool> Any(Expression<Func<TEntity, bool>> predicate);
        Task<IPagedList<TEntity>> Get(Expression<Func<TEntity, object>> sort, int skip, int take, bool ascending);
        Task<IEnumerable<TEntity>> GetQuery(Expression<Func<TEntity, bool>> predicate);
        Task<IPagedList<TEntity>> Get(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, object>> sort, int skip, int take, bool ascending);

        #endregion

        #region Data Operations

        Task Add(TEntity entity);
        Task AddRange(IEnumerable<TEntity> entities);
        Task Update(TEntity entity, object key);
        Task Remove(TEntity entity);
        Task RemoveRange(IEnumerable<TEntity> entities);

        #endregion

    }
}
