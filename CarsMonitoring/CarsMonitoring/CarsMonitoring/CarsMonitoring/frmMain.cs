using CarsMonitoring.Services;
using DevExpress.XtraReports.UserDesigner;
using Locations.DBContext;
using Locations.Models;
using Locations.Repositories;
using Locations.Repositories.Interfaces;
using Locations.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;

namespace CarsMonitoring
{
    public partial class frmMain : Form
    {

        #region Members

        List<Location> locations = new List<Location>();
        readonly List<ZKC3_100> zkCurrentAccessBoards = new List<ZKC3_100>();
        readonly DataTable tblDeviceLogs = new DataTable();
        readonly frmEventLog frmRefusedCardsLog = new frmEventLog();

        #endregion

        #region Constructor

        public frmMain()
        {
            InitializeComponent();
            LocationsDBContext locationsDBContext = new LocationsDBContext();
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<LocationsDBContext, CarsMonitoring.DBContext.Migrations.Configuration>());
            locationsDBContext.Database.Initialize(true);
        }

        #endregion

        #region Methods

        public void AddLog(string strCardNo, string strEventDescription)
        {
            DataRow drCurrentRow = tblDeviceLogs.NewRow();
            drCurrentRow["EventTime"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            drCurrentRow["CardNo"] = strCardNo;
            drCurrentRow["RefusionCause"] = strEventDescription;
            tblDeviceLogs.Rows.InsertAt(drCurrentRow, 0);
        }

        #endregion

        #region Events Handlers

        private void tsmiCars_Click(object sender, EventArgs e)
        {
            try
            {
                frmCars cars = new frmCars();
                cars.Show(this);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private void tsmiRegisterNewCar_Click(object sender, EventArgs e)
        {
            try
            {
                frmCar car = new frmCar();
                car.Show(this);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private void tsmiRegisterNewLocation_Click(object sender, EventArgs e)
        {
            try
            {
                frmLocation loc = new frmLocation();
                loc.Show(this);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private void tsmiLocations_Click(object sender, EventArgs e)
        {
            try
            {
                frmLocations locs = new frmLocations();
                locs.Show(this);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private async void tmrCarsActionsMonitor_Tick(object sender, EventArgs e)
        {
            try
            {
                foreach (var accessControl in zkCurrentAccessBoards)
                {
                    Location location = locations.Where(x => x.Id == accessControl.LocationId).FirstOrDefault();
                    if (!accessControl.IsConnected)
                    {
                        accessControl.IsConnected = accessControl.ConnectByTCP(location.BoardIPAddress, location.BoardSerialPortNumber, location.ComminucationPassword);
                        if (accessControl.IsConnected)
                            AddLog("", $"الموقع [{location.LocationName}] متصل الآن");
                        else
                            continue;
                    }
                    var EventDataSingle = accessControl.ReadEventData();
                    if (EventDataSingle != null)
                    {
                        //tmrCarsActionsMonitor.Stop();
                        CarAction carAction = new CarAction();
                        LocationsDBContext dbContextCarActionService = new LocationsDBContext();
                        IUnitOfWork carActionUnitOfWork = new UnitOfWork(dbContextCarActionService);
                        CarActionService carActionService = new CarActionService(carActionUnitOfWork);
                        LocationsDBContext dbContextCarService = new LocationsDBContext();
                        IUnitOfWork carUnitOfWork = new UnitOfWork(dbContextCarService);
                        CarService carService = new CarService(carUnitOfWork);
                        Car car = null;
                        if (await carService.Any(x => x.CardNo == EventDataSingle.strCardNo))
                        {
                            car = (await carService.GetQuery(x => x.CardNo == EventDataSingle.strCardNo)).FirstOrDefault();
                            if (car != null)
                                carAction.CarId = car.Id;
                        }
                        DateTime.TryParse(EventDataSingle.strTime, out DateTime dtActionDate);
                        if (accessControl.LocationTypeId == 1)
                        {
                            carAction.CardNo = EventDataSingle.strCardNo;
                            carAction.SourceLocationId = accessControl.LocationId;
                            carAction.SourceActionDate = dtActionDate;
                        }
                        else
                        {
                            carAction = (await carActionService.Get(x => x.CardNo == EventDataSingle.strCardNo && x.TargetLocationId == null, null, 0, 1, false)).LastOrDefault();
                            if (await carActionService.Any(x => x.Id > carAction.Id && x.CardNo == EventDataSingle.strCardNo))
                                carAction = null;
                            if (carAction == null)
                            {
                                carAction = new CarAction
                                {
                                    CardNo = EventDataSingle.strCardNo
                                };
                            }
                            carAction.TargetLocationId = accessControl.LocationId;
                            carAction.TargetActionDate = dtActionDate;
                        }
                        if (carAction.Id == 0)
                        {
                            await carActionService.Add(carAction);
                            if (carAction.SourceLocationId > 0 && (carAction.TargetLocationId == null || carAction.TargetLocationId <= 0))
                            {
                                string strImagePath = $@"{System.Configuration.ConfigurationManager.AppSettings["ImagesSavePath"].ToString()}\S{carAction.Id}.jpg";
                                WebClientCameraService.CaptureImage(location.CameraUrl, strImagePath, location.CameraUserName, location.CameraPassword);
                                carAction.SourceImage = strImagePath;
                                if (car == null)
                                    AddLog(carAction.CardNo, "تم تحميل سيارة غير مسجلة");
                                else
                                    AddLog(carAction.CardNo, $"تم تحميل سيارة رقم [{car.CarNo}]");
                            }
                            else
                            {
                                string strImagePath = $@"{System.Configuration.ConfigurationManager.AppSettings["ImagesSavePath"].ToString()}\T{carAction.Id}.jpg";
                                WebClientCameraService.CaptureImage(location.CameraUrl, strImagePath, location.CameraUserName, location.CameraPassword);
                                carAction.TargetImage = strImagePath;
                                if (car == null)
                                    AddLog(carAction.CardNo, "تم تفريغ سيارة غير مسجلة");
                                else
                                    AddLog(carAction.CardNo, $"تم تفريغ سيارة رقم [{car.CarNo}]");
                            }
                            await carActionService.Update(carAction, carAction.Id);
                        }
                        else
                        {
                            string strImagePath = $@"{System.Configuration.ConfigurationManager.AppSettings["ImagesSavePath"]}\T{carAction.Id}.jpg";
                            WebClientCameraService.CaptureImage(location.CameraUrl, strImagePath, location.CameraUserName, location.CameraPassword);
                            carAction.TargetImage = strImagePath;
                            await carActionService.Update(carAction, carAction.Id);
                            if (car == null)
                                AddLog(carAction.CardNo, "تم تفريغ سيارة غير مسجلة");
                            else
                                AddLog(carAction.CardNo, $"تم تفريغ سيارة رقم [{car.CarNo}]");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogErrorSilently(ex);
                AddLog("0", ex.Message);
            }
            finally
            {
                //tmrCarsActionsMonitor.Start();
            }
        }
        private async void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                tblDeviceLogs.Columns.AddRange(new DataColumn[] { new DataColumn("EventTime", typeof(DateTime)), new DataColumn("CardNo", typeof(int)), new DataColumn("RefusionCause", typeof(string)) });
                frmRefusedCardsLog.dgvRefusedCards.DataSource = tblDeviceLogs;
                frmRefusedCardsLog.Show(this);
                LocationsDBContext locationsDBContext = new LocationsDBContext();
                IUnitOfWork locationsUnitOfWork = new UnitOfWork(locationsDBContext);
                LocationService locationService = new LocationService(locationsUnitOfWork);
                locations = (await locationService.GetAll()).ToList();
                if (locations != null && locations.Count > 0)
                {
                    foreach (Location location in locations)
                    {
                        ZKC3_100 zKC3_100 = new ZKC3_100() { LocationId = location.Id, LocationTypeId = location.LocationTypeId };
                        bool connectionResult = zKC3_100.ConnectByTCP(location.BoardIPAddress, location.BoardSerialPortNumber, location.ComminucationPassword);
                        if (connectionResult)
                            AddLog("0", $"تم الاتصال بالموقع [{location.LocationName}] بنجاح");
                        else
                            AddLog("0", $"الموقع [{location.LocationName}] غير متصل");
                        zKC3_100.IsConnected = connectionResult;
                        zkCurrentAccessBoards.Add(zKC3_100);
                    }
                    tmrCarsActionsMonitor.Start();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        #endregion

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                foreach (var accessPoint in zkCurrentAccessBoards)
                    if (accessPoint.IsConnected)
                        accessPoint.Disconnect();
            }
            catch (Exception ex)
            {
                ErrorHandler.LogErrorSilently(ex);
            }
        }

        private void tsmiCarsActions_Click(object sender, EventArgs e)
        {
            try
            {
                frmCarsActionsReport carsActionsReport = new frmCarsActionsReport();
                carsActionsReport.Show(this);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private void tsmiDesignNewReport_Click(object sender, EventArgs e)
        {
            XRDesignRibbonForm frmDesignReport = new XRDesignRibbonForm();
            frmDesignReport.Show(this);
        }
    }
}
