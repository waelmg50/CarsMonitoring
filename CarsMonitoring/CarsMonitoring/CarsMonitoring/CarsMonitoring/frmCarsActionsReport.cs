using CarsMonitoring.Models.DTO;
using DevExpress.XtraReports.UI;
using Locations.DBContext;
using Locations.Repositories;
using Locations.Repositories.Interfaces;
using Locations.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;

namespace CarsMonitoring
{
    public partial class frmCarsActionsReport : CarsMonitoring.frmBase
    {
        readonly IUnitOfWork uow;
        public frmCarsActionsReport()
        {
            InitializeComponent();
            LocationsDBContext locationsDBContext = new LocationsDBContext();
            uow = new UnitOfWork(locationsDBContext);
        }
        async Task<IEnumerable<CarActionReport>> GetCarsActions()
        {
            CarActionService carActionService = new CarActionService(uow);
            DateTime? dtSourceFromDate = null;
            if (dtpSourceFromDateTime.Checked)
                dtSourceFromDate = dtpSourceFromDateTime.Value;
            DateTime? dtSourceToDate = null;
            if (dtpSourceToDateTime.Checked)
                dtSourceToDate = dtpSourceToDateTime.Value;
            DateTime? dtTargetFromDate = null;
            if (dtpTargetFromDateTime.Checked)
                dtTargetFromDate = dtpTargetFromDateTime.Value;
            DateTime? dtTargetToDate = null;
            if (dtpTargetToDateTime.Checked)
                dtTargetToDate = dtpTargetToDateTime.Value;
            string carNo = null;
            if (!string.IsNullOrWhiteSpace(txtCarNo.Text))
                carNo = txtCarNo.Text;
            string projectName = null;
            if (!string.IsNullOrWhiteSpace(txtProjectName.Text))
                projectName = txtProjectName.Text;
            string executingCompany = null;
            if (!string.IsNullOrWhiteSpace(txtExecutingCompany.Text))
                executingCompany = txtExecutingCompany.Text;
            string transportContractor = null;
            if (!string.IsNullOrWhiteSpace(txtTransportContractor.Text))
                transportContractor = txtTransportContractor.Text;
            return await carActionService.GetCarsActionsReport(dtSourceFromDate, dtSourceToDate, dtTargetFromDate, dtTargetToDate, carNo, projectName, executingCompany, transportContractor);
        }
        private async void btnDisplayData_Click(object sender, EventArgs e)
        {
            try
            {
                dgvCarsActions.DataSource = await GetCarsActions();
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            var ReportDataSource = await GetCarsActions();
            XtraReport rptCarsActions = new XtraReport();
            rptCarsActions.LoadLayout($@"{Application.StartupPath}\Reports\rptCarsActions.repx");
            rptCarsActions.DataSource = ReportDataSource.ToList();
            rptCarsActions.ShowPreviewDialog();
        }

        private void dgvCarsActions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCarsActions.Columns[e.ColumnIndex].Name == "SourceImageValue")
            {
                if (e.RowIndex >= 0 && e.Value == null)
                {
                    string imagePath = dgvCarsActions["SourceImage", e.RowIndex].Value as string;
                    if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                    {
                        try
                        {
                            e.Value = Image.FromFile(imagePath);
                            e.FormattingApplied = true;
                        }
                        catch (Exception ex) { ErrorHandler.LogError(ex); }
                    }
                }
            }
            if (dgvCarsActions.Columns[e.ColumnIndex].Name == "TargetImageValue")
            {
                if (e.RowIndex >= 0 && e.Value == null)
                {
                    string imagePath = dgvCarsActions["TargetImage", e.RowIndex].Value as string;
                    if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                    {
                        try
                        {
                            e.Value = Image.FromFile(imagePath);
                            e.FormattingApplied = true;
                        }
                        catch (Exception ex) { ErrorHandler.LogError(ex); }
                    }
                }
            }
        }

        private void dgvCarsActions_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e != null && (e.ColumnIndex == dgvCarsActions.Columns["SourceImageValue"].Index || e.ColumnIndex == dgvCarsActions.Columns["TargetImageValue"].Index))
            {
                var cellValue = dgvCarsActions[e.ColumnIndex, e.RowIndex].EditedFormattedValue as Image;
                if (cellValue != null)
                {
                    frmDIsplayImage displayImage = new frmDIsplayImage(cellValue);
                    displayImage.Show(this);
                }
            }
        }
    }
}