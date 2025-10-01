using CarsMonitoring.Models.DTO;
using Locations.Models;
using Locations.Models.DTO;
using Locations.Repositories.Interfaces;
using Locations.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Linq;

namespace Locations.Services
{
    public class CarActionService : IBaseServiceInterface<CarAction>
    {

        #region Members

        readonly IUnitOfWork _uow;

        #endregion

        #region Constructor

        public CarActionService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        #endregion

        #region Methods

        public async Task Add(CarAction entity)
        {
            await _uow.repCarsActions.Add(entity);
            await _uow.Complete();
        }
        public async Task AddRange(IEnumerable<CarAction> entities)
        {
            await _uow.repCarsActions.AddRange(entities);
            await _uow.Complete();
        }
        public async Task<bool> Any(Expression<Func<CarAction, bool>> predicate)
        {
            return await _uow.repCarsActions.Any(predicate);
        }
        public async Task<CarAction> Get(object id)
        {
            return await _uow.repCarsActions.Get(id);
        }
        public async Task<IPagedList<CarAction>> Get(Expression<Func<CarAction, object>> sort, int skip, int take, bool ascending)
        {
            return await _uow.repCarsActions.Get(sort, skip, take, ascending);
        }
        public async Task<IPagedList<CarAction>> Get(Expression<Func<CarAction, bool>> predicate, Expression<Func<CarAction, object>> sort, int skip, int take, bool ascending)
        {
            return await _uow.repCarsActions.Get(predicate, sort, skip, take, ascending);
        }
        public async Task<IEnumerable<CarAction>> GetAll()
        {
            return await _uow.repCarsActions.GetAll();
        }
        public async Task<IEnumerable<CarAction>> GetQuery(Expression<Func<CarAction, bool>> predicate)
        {
            return await _uow.repCarsActions.GetQuery(predicate);
        }
        public async Task<IEnumerable<CarActionReport>> GetCarsActionsReport(DateTime? fromSourceDate, DateTime? toSourceDate, DateTime? fromTargetDate, DateTime? toTargetDate, string carNo, string projectName, string executingCompany, string transportContractor)
        {
            var query = from ca in _uow.repCarsActions.Table
                        join c in _uow.repCars.Table on ca.CarId equals c.Id into cars
                        from c in cars.DefaultIfEmpty()
                        where (fromSourceDate == null || ca.SourceActionDate >= fromSourceDate) && (toSourceDate == null || ca.SourceActionDate <= toSourceDate) && (fromTargetDate == null || ca.TargetActionDate >= fromTargetDate) && (toTargetDate == null || ca.TargetActionDate <= toTargetDate) && (carNo == null || c.CardNo == carNo) && (projectName == null || c.ProjectName.Contains(projectName)) && (executingCompany == null || c.ExecutingCompany.Contains(executingCompany)) && (transportContractor == null || c.TransportContractor.Contains(transportContractor))
                        select new CarActionReport() { CardNo = ca.CardNo, CarNo = c == null ? string.Empty : c.CarNo, SourceActionDate = ca.SourceActionDate, SourceImage = ca.SourceImage, TargetActionDate = ca.TargetActionDate, TargetImage = ca.TargetImage };
            var Result = await Task.Run(() => query.ToList());
            foreach (var result in Result)
                result.Duration = result.SourceActionDate == null || result.TargetActionDate == null ? string.Empty : result.TargetActionDate.Value.Subtract(result.SourceActionDate.Value).ToString(@"dd\:hh\:mm\:ss");
            return Result;
        }
        public async Task Remove(CarAction entity)
        {
            await _uow.repCarsActions.Remove(entity);
            await _uow.Complete();
        }
        public async Task RemoveRange(IEnumerable<CarAction> entities)
        {
            await _uow.repCarsActions.RemoveRange(entities);
            await _uow.Complete();
        }
        public async Task Update(CarAction entity, object key)
        {
            await _uow.repCarsActions.Update(entity, key);
            await _uow.Complete();
        }

        #endregion

    }
}
