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
    public class CarService : IBaseServiceInterface<Car>
    {

        #region Members

        readonly IUnitOfWork _uow;

        #endregion

        public CarService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        #region Methods

        public async Task Add(Car entity)
        {
            await _uow.repCars.Add(entity);
            await _uow.Complete();
        }
        public async Task AddRange(IEnumerable<Car> entities)
        {
            await _uow.repCars.AddRange(entities);
            await _uow.Complete();
        }
        public async Task<bool> Any(Expression<Func<Car, bool>> predicate)
        {
            return await _uow.repCars.Any(predicate);
        }
        public async Task<Car> Get(object id)
        {
            return await _uow.repCars.Get(id);
        }
        public async Task<IPagedList<Car>> Get(Expression<Func<Car, object>> sort, int skip, int take, bool ascending)
        {
            return await _uow.repCars.Get(sort, skip, take, ascending);
        }
        public async Task<IPagedList<Car>> Get(Expression<Func<Car, bool>> predicate, Expression<Func<Car, object>> sort, int skip, int take, bool ascending)
        {
            return await _uow.repCars.Get(predicate, sort, skip, take, ascending);
        }
        public async Task<IEnumerable<Car>> GetAll()
        {
            return await _uow.repCars.GetAll();
        }
        public async Task<IEnumerable<Car>> GetQuery(Expression<Func<Car, bool>> predicate)
        {
            return await _uow.repCars.GetQuery(predicate);
        }
        public async Task Remove(Car entity)
        {
            await _uow.repCars.Remove(entity);
            await _uow.Complete();
        }
        public async Task RemoveRange(IEnumerable<Car> entities)
        {
            await _uow.repCars.RemoveRange(entities);
            await _uow.Complete();
        }
        public async Task Update(Car entity, object key)
        {
            await _uow.repCars.Update(entity, key);
            await _uow.Complete();
        }

        #endregion
    }
}
