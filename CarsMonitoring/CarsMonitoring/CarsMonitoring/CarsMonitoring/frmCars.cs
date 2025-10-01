using Locations.DBContext;
using Locations.Models;
using Locations.Repositories;
using Locations.Repositories.Interfaces;
using Locations.Services;
using System;
using System.Data;
using System.Linq;

namespace CarsMonitoring
{
    public partial class frmCars : CarsMonitoring.frmBase
    {
        IUnitOfWork uow;
        public frmCars()
        {
            InitializeComponent();
            LocationsDBContext locationsDBContext = new LocationsDBContext();
            uow = new UnitOfWork(locationsDBContext);
        }

        private async void btnDisplayData_Click(object sender, EventArgs e)
        {
            CarService carService = new CarService(uow);
            if (string.IsNullOrWhiteSpace(txtFilterByData.Text))
                dgvCars.DataSource = (await carService.Get(null, 0, 20, false)).Select(x => new { x.Id, x.ProjectName, x.CarNo, x.CardNo }).ToList();
            else
                dgvCars.DataSource = (await carService.Get(x => x.CardNo == txtFilterByData.Text || x.CarNo.Contains(txtFilterByData.Text) || x.TransportContractor.Contains(txtFilterByData.Text) || x.DriverName.Contains(txtFilterByData.Text) || x.ExecutingCompany.Contains(txtFilterByData.Text) || x.ProjectName.Contains(txtFilterByData.Text), null, 0, 20, false)).Select(x => new { x.Id, x.ProjectName, x.CarNo, x.CardNo }).ToList();
        }

        private async void dgvCars_DoubleClick(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count > 0)
            {
                int carId = Convert.ToInt32(dgvCars.SelectedRows[0].Cells["Id"].Value);
                if (carId > 0)
                {
                    CarService carService = new CarService(uow);
                    Car car = await carService.Get(carId);
                    frmCar frmCr = new frmCar() { car = car };
                    frmCr.Show(this);
                }
            }
        }

        private async void frmCars_Load(object sender, EventArgs e)
        {
            CarService carService = new CarService(uow);
            dgvCars.DataSource = (await carService.Get(null, 0, 20, false)).Select(x => new { x.Id, x.ProjectName, x.CarNo, x.CardNo }).ToList();
        }
    }
}
