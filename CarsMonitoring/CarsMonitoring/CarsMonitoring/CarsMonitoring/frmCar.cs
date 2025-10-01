using Locations.DBContext;
using Locations.Models;
using Locations.Repositories;
using Locations.Repositories.Interfaces;
using Locations.Services;
using System;
using System.Drawing;
using System.Windows.Forms;
using Utilities;

namespace CarsMonitoring
{
    public partial class frmCar : CarsMonitoring.frmBase
    {
        internal Car car = new Car();
        readonly IUnitOfWork uow;

        public frmCar()
        {
            InitializeComponent();
            LocationsDBContext locationsDBContext = new LocationsDBContext();
            uow = new UnitOfWork(locationsDBContext);
        }
        bool ValidateForm()
        {
            errprovCars.Clear();
            bool bResult = true;
            if (string.IsNullOrWhiteSpace(txtCardNo.Text))
            {
                errprovCars.SetError(txtCardNo, "أدخل رقم الكارت");
                bResult = false;
            }
            if (!string.IsNullOrWhiteSpace(txtPayLoad.Text) && !Helper.CheckNumberInt(txtPayLoad.Text))
            {
                errprovCars.SetError(txtPayLoad, "أدخل حمولة صحيحة");
                bResult = false;
            }
            return bResult;
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                if (car == null)
                {
                    car = new Car()
                    {
                        CardNo = txtCardNo.Text.TrimStart('0'),
                        CarNo = txtCarNo.Text,
                        ContractBeginDate = dtpContractBeginDate.Value,
                        ContractEndDate = dtpContractEndDate.Value,
                        DriverName = txtDriverName.Text,
                        ExecutingCompany = txtExecutingCompany.Text,
                        PayLoad = Convert.ToInt32(txtPayLoad.Text),
                        ProjectName = txtProjectName.Text,
                        TransportContractor = txtTransportContractor.Text,
                        CarColor = txtCarColor.Text,
                        CarImage = lblCarImage.Text,
                    };
                }
                else
                {
                    car.CardNo = txtCardNo.Text.TrimStart('0');
                    car.CarNo = txtCarNo.Text;
                    car.ContractBeginDate = dtpContractBeginDate.Value;
                    car.ContractEndDate = dtpContractEndDate.Value;
                    car.DriverName = txtDriverName.Text;
                    car.ExecutingCompany = txtExecutingCompany.Text;
                    car.PayLoad = Convert.ToInt32(txtPayLoad.Text);
                    car.ProjectName = txtProjectName.Text;
                    car.TransportContractor = txtTransportContractor.Text;
                    car.CarColor = txtCarColor.Text;
                    car.CarImage = lblCarImage.Text;
                }
                CarService carService = new CarService(uow);
                if (car.Id == 0)
                    await carService.Add(car);
                else
                    await carService.Update(car, car.Id);
                Helper.ShowMessage("تم الحفظ بنجاح");
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (car.Id == 0)
            {
                dtpContractBeginDate.Value = dtpContractEndDate.Value = DateTime.Now;
                txtCardNo.Text = txtCarNo.Text = txtDriverName.Text = txtExecutingCompany.Text = txtPayLoad.Text = txtProjectName.Text = txtTransportContractor.Text = txtCarColor.Text = lblCarImage.Text = string.Empty;
                picbxCarImage.BackgroundImage = null;
            }
            else
                frmCar_Load(sender, e);
        }

        private void frmCar_Load(object sender, EventArgs e)
        {
            if (car != null && car.Id > 0)
            {
                txtCardNo.Text = car.CardNo;
                txtCarNo.Text = car.CarNo;
                txtDriverName.Text = car.DriverName;
                txtExecutingCompany.Text = car.ExecutingCompany;
                txtPayLoad.Text = car.PayLoad.ToString();
                txtProjectName.Text = car.ProjectName;
                txtTransportContractor.Text = car.TransportContractor;
                txtCarColor.Text = car.CarColor;
                dtpContractBeginDate.Value = car.ContractBeginDate.GetValueOrDefault();
                dtpContractEndDate.Value = car.ContractEndDate.GetValueOrDefault();
                lblCarImage.Text = car.CarImage;
                if (System.IO.File.Exists(car.CarImage))
                    picbxCarImage.BackgroundImage = Image.FromFile(car.CarImage);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog() { Title = "مراقبة السيارات - صورة السيارة", Multiselect = false };
            openFileDialog.ShowDialog();
            if (!string.IsNullOrWhiteSpace(openFileDialog.FileName))
            {
                try
                {
                    picbxCarImage.BackgroundImage = Image.FromFile(openFileDialog.FileName);
                    lblCarImage.Text = openFileDialog.FileName;
                }
                catch (Exception ex)
                {
                    ErrorHandler.LogError(ex);
                }
            }
        }
    }
}
