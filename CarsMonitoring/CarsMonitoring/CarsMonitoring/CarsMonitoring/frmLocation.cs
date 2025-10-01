using Locations.DBContext;
using Locations.Models;
using Locations.Repositories;
using Locations.Repositories.Interfaces;
using Locations.Services;
using System;
using Utilities;

namespace CarsMonitoring
{
    public partial class frmLocation : CarsMonitoring.frmBase
    {
        internal Location location;
        readonly IUnitOfWork uow;

        public frmLocation()
        {
            InitializeComponent();
            LocationsDBContext locationsDBContext = new LocationsDBContext();
            uow = new UnitOfWork(locationsDBContext);
        }
        #region Private Methods

        bool ValidateForm()
        {
            errprovLocations.Clear();
            bool bResult = true;
            if (string.IsNullOrWhiteSpace(txtLocationName.Text))
            {
                errprovLocations.SetError(txtLocationName, "أدخل اسم الموقع");
                bResult = false;
            }
            if (string.IsNullOrWhiteSpace(txtBoardIPAddress.Text))
            {
                errprovLocations.SetError(txtBoardIPAddress, "أدخل عنوان اللوحة");
                bResult = false;
            }
            if (string.IsNullOrWhiteSpace(txtBoardSerialPortNo.Text))
            {
                errprovLocations.SetError(txtBoardSerialPortNo, "أدخل رقم منفذ اللوحة");
                bResult = false;
            }
            else if (!Helper.CheckNumberInt(txtBoardSerialPortNo.Text))
            {
                errprovLocations.SetError(txtBoardSerialPortNo, "رقم منفذ اللوحة غير صحيح");
                bResult = false;
            }
            if (!string.IsNullOrWhiteSpace(txtBoardSerialNo.Text) && !Helper.CheckNumberInt(txtBoardSerialNo.Text))
            {
                errprovLocations.SetError(txtBoardSerialNo, "سيريال اللوحة غير صحيح");
                bResult = false;
            }
            if (!string.IsNullOrWhiteSpace(txtNoOfGates.Text) && !Helper.CheckNumberInt(txtNoOfGates.Text))
            {
                errprovLocations.SetError(txtNoOfGates, "عدد البوابات غير صحيح");
                bResult = false;
            }
            return bResult;
        }

        #endregion
        private void frmLocation_Load(object sender, EventArgs e)
        {
            if (location != null && location.Id > 0)
            {
                txtLocationName.Text = location.LocationName;
                txtNoOfGates.Text = location.NoOfGates.ToString();
                txtBoardDomainName.Text = location.DomainName;
                txtBoardIPAddress.Text = location.BoardIPAddress;
                txtBoardSerialPortNo.Text = location.BoardSerialPortNumber.ToString();
                txtBoardComminucationPassword.Text = location.ComminucationPassword;
                txtBoardSerialNo.Text = location.SerailNumber.ToString();
                if (location.LocationTypeId == 1)
                    rdbtnSource.Checked = true;
                else
                    rdbtnDestination.Checked = true;
                txtCameraUserName.Text = location.CameraUserName;
                txtCameraUrl.Text = location.CameraUrl;
                txtCameraPassword.Text = location.CameraPassword;
                txtCameraIPAddress.Text = location.CameraIPAddress;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateForm())
                {
                    if (location == null)
                    {
                        location = new Locations.Models.Location()
                        {
                            LocationName = txtLocationName.Text,
                            NoOfGates = Convert.ToByte(txtNoOfGates.Text),
                            DomainName = txtBoardDomainName.Text,
                            BoardIPAddress = txtBoardIPAddress.Text,
                            BoardSerialPortNumber = Convert.ToInt32(txtBoardSerialPortNo.Text),
                            ComminucationPassword = txtBoardComminucationPassword.Text,
                            SerailNumber = Convert.ToInt32(txtBoardSerialNo.Text),
                            LocationTypeId = rdbtnSource.Checked ? 1 : 2,
                            CameraIPAddress = txtCameraIPAddress.Text,
                            CameraPassword = txtCameraPassword.Text,
                            CameraUrl = txtCameraUrl.Text,
                            CameraUserName = txtCameraUserName.Text,
                        };
                    }
                    else
                    {
                        location.LocationName = txtLocationName.Text;
                        location.NoOfGates = Convert.ToByte(txtNoOfGates.Text);
                        location.DomainName = txtBoardDomainName.Text;
                        location.BoardIPAddress = txtBoardIPAddress.Text;
                        location.BoardSerialPortNumber = Convert.ToInt32(txtBoardSerialPortNo.Text);
                        location.ComminucationPassword = txtBoardComminucationPassword.Text;
                        location.SerailNumber = Convert.ToInt32(txtBoardSerialNo.Text);
                        location.LocationTypeId = rdbtnSource.Checked ? 1 : 2;
                        location.CameraIPAddress = txtCameraIPAddress.Text;
                        location.CameraUserName = txtCameraUserName.Text;
                        location.CameraPassword = txtCameraPassword.Text;
                        location.CameraUrl = txtCameraUrl.Text;
                    }
                    LocationService locationService = new LocationService(uow);
                    if (location.Id == 0)
                        await locationService.Add(location);
                    else
                        await locationService.Update(location, location.Id);
                    Helper.ShowMessage("تم الحفظ بنجاح");
                    Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (location.Id == 0)
            {
                txtBoardComminucationPassword.Text = txtBoardDomainName.Text = txtBoardIPAddress.Text = txtBoardSerialNo.Text = txtBoardSerialPortNo.Text = txtLocationName.Text = txtNoOfGates.Text = txtCameraIPAddress.Text = txtCameraPassword.Text = txtCameraUrl.Text = txtCameraUserName.Text = string.Empty;
                rdbtnSource.Checked = true;
            }
            else
                frmLocation_Load(sender, e);
        }
    }
}
