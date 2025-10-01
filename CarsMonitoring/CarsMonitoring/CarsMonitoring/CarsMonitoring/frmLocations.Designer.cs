namespace CarsMonitoring
{
    partial class frmLocations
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDisplayData = new System.Windows.Forms.Button();
            this.txtFilterByData = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvLocations = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LocationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BoardIPAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocations)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnDisplayData);
            this.panel1.Controls.Add(this.txtFilterByData);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(923, 140);
            this.panel1.TabIndex = 1;
            // 
            // btnDisplayData
            // 
            this.btnDisplayData.Location = new System.Drawing.Point(434, 92);
            this.btnDisplayData.Name = "btnDisplayData";
            this.btnDisplayData.Size = new System.Drawing.Size(118, 30);
            this.btnDisplayData.TabIndex = 2;
            this.btnDisplayData.Text = "عرض البيانات";
            this.btnDisplayData.UseVisualStyleBackColor = true;
            this.btnDisplayData.Click += new System.EventHandler(this.btnDisplayData_Click);
            // 
            // txtFilterByData
            // 
            this.txtFilterByData.Location = new System.Drawing.Point(322, 44);
            this.txtFilterByData.Name = "txtFilterByData";
            this.txtFilterByData.Size = new System.Drawing.Size(266, 24);
            this.txtFilterByData.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(594, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "تصفية البيانات";
            // 
            // dgvLocations
            // 
            this.dgvLocations.AllowUserToAddRows = false;
            this.dgvLocations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.LocationName,
            this.BoardIPAddress});
            this.dgvLocations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLocations.Location = new System.Drawing.Point(0, 140);
            this.dgvLocations.Name = "dgvLocations";
            this.dgvLocations.RowHeadersWidth = 51;
            this.dgvLocations.RowTemplate.Height = 26;
            this.dgvLocations.Size = new System.Drawing.Size(923, 310);
            this.dgvLocations.TabIndex = 2;
            this.dgvLocations.DoubleClick += new System.EventHandler(this.dgvLocations_DoubleClick);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "ID";
            this.Id.MinimumWidth = 6;
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            this.Id.Width = 125;
            // 
            // LocationName
            // 
            this.LocationName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.LocationName.DataPropertyName = "LocationName";
            this.LocationName.HeaderText = "اسم الموقع";
            this.LocationName.MinimumWidth = 6;
            this.LocationName.Name = "LocationName";
            this.LocationName.ReadOnly = true;
            // 
            // BoardIPAddress
            // 
            this.BoardIPAddress.DataPropertyName = "BoardIPAddress";
            this.BoardIPAddress.HeaderText = "رقم اللوحة (IP Address)";
            this.BoardIPAddress.MinimumWidth = 6;
            this.BoardIPAddress.Name = "BoardIPAddress";
            this.BoardIPAddress.ReadOnly = true;
            this.BoardIPAddress.Width = 250;
            // 
            // frmLocations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.ClientSize = new System.Drawing.Size(923, 450);
            this.Controls.Add(this.dgvLocations);
            this.Controls.Add(this.panel1);
            this.Name = "frmLocations";
            this.Text = "مراقبة السيارات - المواقع";
            this.Load += new System.EventHandler(this.frmLocations_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocations)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDisplayData;
        private System.Windows.Forms.TextBox txtFilterByData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvLocations;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn LocationName;
        private System.Windows.Forms.DataGridViewTextBoxColumn BoardIPAddress;
    }
}
