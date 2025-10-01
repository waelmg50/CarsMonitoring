using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CarsMonitoring
{
    public partial class frmDisplayReport : CarsMonitoring.frmBase
    {
        public frmDisplayReport()
        {
            InitializeComponent();
        }
        public object ReportDocumnet
        {
            get
            {
                return docvwrDisplayReport.DocumentSource;
            }
            set
            {
                docvwrDisplayReport.DocumentSource = value;
            }
        }
    }
}
