using Locations.DBContext;
using Locations.Repositories;
using Locations.Repositories.Interfaces;
using Locations.Services;
using System;
using System.Data;
using System.Linq;
using Utilities;

namespace CarsMonitoring
{
    public partial class frmLocations : CarsMonitoring.frmBase
    {
        IUnitOfWork uow;
        public frmLocations()
        {
            InitializeComponent();
            LocationsDBContext locationsDBContext = new LocationsDBContext();
            uow = new UnitOfWork(locationsDBContext);
        }

        private async void frmLocations_Load(object sender, EventArgs e)
        {
            LocationService locationService = new LocationService(uow);
            dgvLocations.DataSource = (await locationService.GetAll()).Select(x => new { x.Id, x.BoardIPAddress, x.LocationName }).ToList();
        }

        private async void btnDisplayData_Click(object sender, EventArgs e)
        {
            try
            {
                LocationService locationService = new LocationService(uow);
                if (string.IsNullOrWhiteSpace(txtFilterByData.Text))
                    dgvLocations.DataSource = (await locationService.GetAll()).Select(x => new { x.Id, x.BoardIPAddress, x.LocationName }).ToList();
                else
                    dgvLocations.DataSource = (await locationService.GetQuery(x => x.LocationName.Contains(txtFilterByData.Text))).Select(x => new { x.Id, x.BoardIPAddress, x.LocationName }).ToList();
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private async void dgvLocations_DoubleClick(object sender, EventArgs e)
        {
            if (dgvLocations.SelectedRows.Count > 0)
            {
                int locationId = Convert.ToInt32(dgvLocations.SelectedRows[0].Cells["Id"].Value);
                if (locationId > 0)
                {
                    LocationService locationService = new LocationService(uow);
                    Locations.Models.Location location = await locationService.Get(locationId);
                    frmLocation frmLctn = new frmLocation()
                    {
                        location = location
                    };
                    frmLctn.Show(this);
                }
            }
        }
    }
}
