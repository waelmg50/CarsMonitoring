using Locations.DBContext;
using Locations.Models;
using Locations.Repositories.Interfaces;
using PharmaSearchDashBoard.Repositories.Interfaces;
using System.Threading.Tasks;

namespace Locations.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        #region Members

        readonly LocationsDBContext _dataContext;
        IRepository<Car> _repCars;
        IRepository<CarAction> _repCarsActions;
        IRepository<Location> _repLocations;

        #endregion

        public UnitOfWork(LocationsDBContext dataContext)
        {
            _dataContext = dataContext;
        }

        public IRepository<Car> repCars { get => _repCars ?? new Repository<Car>(_dataContext); }
        public IRepository<CarAction> repCarsActions { get => _repCarsActions ?? new Repository<CarAction>(_dataContext); }
        public IRepository<Location> repLocations { get => _repLocations ?? new Repository<Location>(_dataContext); }

        #region Methods

        public async Task Complete()
        {
            await _dataContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            _dataContext.Dispose();
            _repCars = null;
            _repCarsActions = null;
            _repLocations = null;
        }

        #endregion

    }
}
