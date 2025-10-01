using Locations.Models;
using Locations.Models.DTO;
using Locations.Repositories.Interfaces;
using Locations.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Locations.Services
{
    public class LocationService : IBaseServiceInterface<Location>
    {

        #region Members

        readonly IUnitOfWork _uow;

        #endregion

        public LocationService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        #region Methods

        public async Task Add(Location entity)
        {
            await _uow.repLocations.Add(entity);
            await _uow.Complete();
        }
        public async Task AddRange(IEnumerable<Location> entities)
        {
            await _uow.repLocations.AddRange(entities);
            await _uow.Complete();
        }
        public async Task<bool> Any(Expression<Func<Location, bool>> predicate)
        {
            return await _uow.repLocations.Any(predicate);
        }
        public async Task<Location> Get(object id)
        {
            return await _uow.repLocations.Get(id);
        }
        public async Task<IPagedList<Location>> Get(Expression<Func<Location, object>> sort, int skip, int take, bool ascending)
        {
            return await _uow.repLocations.Get(sort, skip, take, ascending);
        }
        public async Task<IPagedList<Location>> Get(Expression<Func<Location, bool>> predicate, Expression<Func<Location, object>> sort, int skip, int take, bool ascending)
        {
            return await _uow.repLocations.Get(predicate, sort, skip, take, ascending);
        }
        public async Task<IEnumerable<Location>> GetAll()
        {
            return await _uow.repLocations.GetAll();
        }
        public async Task<IEnumerable<Location>> GetQuery(Expression<Func<Location, bool>> predicate)
        {
            return await _uow.repLocations.GetQuery(predicate);
        }
        public async Task Remove(Location entity)
        {
            await _uow.repLocations.Remove(entity);
            await _uow.Complete();
        }
        public async Task RemoveRange(IEnumerable<Location> entities)
        {
            await _uow.repLocations.RemoveRange(entities);
            await _uow.Complete();
        }
        public async Task Update(Location entity, object key)
        {
            await _uow.repLocations.Update(entity, key);
            await _uow.Complete();
        }

        #endregion

    }
}

