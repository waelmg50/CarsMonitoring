namespace CarsMonitoring
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.السياراتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRegisterNewCar = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCars = new System.Windows.Forms.ToolStripMenuItem();
            this.المواقعToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRegisterNewLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiLocations = new System.Windows.Forms.ToolStripMenuItem();
            this.التقاريرToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCarsActions = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDesignNewReport = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.tmrCarsActionsMonitor = new System.Windows.Forms.Timer(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.السياراتToolStripMenuItem,
            this.المواقعToolStripMenuItem,
            this.التقاريرToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip.Size = new System.Drawing.Size(1082, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // السياراتToolStripMenuItem
            // 
            this.السياراتToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiRegisterNewCar,
            this.tsmiCars});
            this.السياراتToolStripMenuItem.Name = "السياراتToolStripMenuItem";
            this.السياراتToolStripMenuItem.Size = new System.Drawing.Size(77, 24);
            this.السياراتToolStripMenuItem.Text = "السيارات";
            // 
            // tsmiRegisterNewCar
            // 
            this.tsmiRegisterNewCar.Name = "tsmiRegisterNewCar";
            this.tsmiRegisterNewCar.Size = new System.Drawing.Size(215, 26);
            this.tsmiRegisterNewCar.Text = "تسجيل سيارة جديدة";
            this.tsmiRegisterNewCar.Click += new System.EventHandler(this.tsmiRegisterNewCar_Click);
            // 
            // tsmiCars
            // 
            this.tsmiCars.Name = "tsmiCars";
            this.tsmiCars.Size = new System.Drawing.Size(215, 26);
            this.tsmiCars.Text = "السيارات";
            this.tsmiCars.Click += new System.EventHandler(this.tsmiCars_Click);
            // 
            // المواقعToolStripMenuItem
            // 
            this.المواقعToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiRegisterNewLocation,
            this.tsmiLocations});
            this.المواقعToolStripMenuItem.Name = "المواقعToolStripMenuItem";
            this.المواقعToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.المواقعToolStripMenuItem.Text = "المواقع";
            // 
            // tsmiRegisterNewLocation
            // 
            this.tsmiRegisterNewLocation.Name = "tsmiRegisterNewLocation";
            this.tsmiRegisterNewLocation.Size = new System.Drawing.Size(206, 26);
            this.tsmiRegisterNewLocation.Text = "تسجيل موقع جديد";
            this.tsmiRegisterNewLocation.Click += new System.EventHandler(this.tsmiRegisterNewLocation_Click);
            // 
            // tsmiLocations
            // 
            this.tsmiLocations.Name = "tsmiLocations";
            this.tsmiLocations.Size = new System.Drawing.Size(206, 26);
            this.tsmiLocations.Text = "المواقع";
            this.tsmiLocations.Click += new System.EventHandler(this.tsmiLocations_Click);
            // 
            // التقاريرToolStripMenuItem
            // 
            this.التقاريرToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiCarsActions,
            this.tsmiDesignNewReport});
            this.التقاريرToolStripMenuItem.Name = "التقاريرToolStripMenuItem";
            this.التقاريرToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            this.التقاريرToolStripMenuItem.Text = "التقارير";
            // 
            // tsmiCarsActions
            // 
            this.tsmiCarsActions.Name = "tsmiCarsActions";
            this.tsmiCarsActions.Size = new System.Drawing.Size(221, 26);
            this.tsmiCarsActions.Text = "حركات السيارات";
            this.tsmiCarsActions.Click += new System.EventHandler(this.tsmiCarsActions_Click);
            // 
            // tsmiDesignNewReport
            // 
            this.tsmiDesignNewReport.Name = "tsmiDesignNewReport";
            this.tsmiDesignNewReport.Size = new System.Drawing.Size(221, 26);
            this.tsmiDesignNewReport.Text = "Design New Report";
            this.tsmiDesignNewReport.Click += new System.EventHandler(this.tsmiDesignNewReport_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 668);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            this.statusStrip.Size = new System.Drawing.Size(1082, 26);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(49, 20);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // tmrCarsActionsMonitor
            // 
            this.tmrCarsActionsMonitor.Interval = 200;
            this.tmrCarsActionsMonitor.Tick += new System.EventHandler(this.tmrCarsActionsMonitor_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 694);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "مراقبة السيارات - الرئيسية";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem السياراتToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiRegisterNewCar;
        private System.Windows.Forms.ToolStripMenuItem tsmiCars;
        private System.Windows.Forms.ToolStripMenuItem المواقعToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiRegisterNewLocation;
        private System.Windows.Forms.ToolStripMenuItem tsmiLocations;
        private System.Windows.Forms.Timer tmrCarsActionsMonitor;
        private System.Windows.Forms.ToolStripMenuItem التقاريرToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiCarsActions;
        private System.Windows.Forms.ToolStripMenuItem tsmiDesignNewReport;
    }
}



