using Locations.Models;
using PharmaSearchDashBoard.Repositories.Interfaces;
using System;
using System.Threading.Tasks;

namespace Locations.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {

        #region Repositories

        IRepository<Car> repCars { get; }
        IRepository<CarAction> repCarsActions { get; }
        IRepository<Location> repLocations { get; }

        #endregion

        #region Methods

        Task Complete();

        #endregion

    }
}
