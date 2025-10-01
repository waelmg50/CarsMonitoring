namespace CarsMonitoring
{
    partial class frmCarsActionsReport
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
            this.dtpSourceFromDateTime = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpSourceToDateTime = new System.Windows.Forms.DateTimePicker();
            this.txtCarNo = new System.Windows.Forms.TextBox();
            this.txtProjectName = new System.Windows.Forms.TextBox();
            this.txtExecutingCompany = new System.Windows.Forms.TextBox();
            this.txtTransportContractor = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnDisplayData = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.dgvCarsActions = new System.Windows.Forms.DataGridView();
            this.CarNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SourceActionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SourceImage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SourceImageValue = new System.Windows.Forms.DataGridViewImageColumn();
            this.TargetActionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TargetImage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TargetImageValue = new System.Windows.Forms.DataGridViewImageColumn();
            this.Duration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpTargetToDateTime = new System.Windows.Forms.DateTimePicker();
            this.dtpTargetFromDateTime = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarsActions)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpSourceFromDateTime
            // 
            this.dtpSourceFromDateTime.Checked = false;
            this.dtpSourceFromDateTime.CustomFormat = "yyyy-MM-dd hh:mm:ss tt";
            this.dtpSourceFromDateTime.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtpSourceFromDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSourceFromDateTime.Location = new System.Drawing.Point(199, 21);
            this.dtpSourceFromDateTime.Name = "dtpSourceFromDateTime";
            this.dtpSourceFromDateTime.RightToLeftLayout = true;
            this.dtpSourceFromDateTime.ShowCheckBox = true;
            this.dtpSourceFromDateTime.Size = new System.Drawing.Size(214, 24);
            this.dtpSourceFromDateTime.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "من تاريخ تحميل";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(467, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "إلى تاريخ تحميل";
            // 
            // dtpSourceToDateTime
            // 
            this.dtpSourceToDateTime.Checked = false;
            this.dtpSourceToDateTime.CustomFormat = "yyyy-MM-dd hh:mm:ss tt";
            this.dtpSourceToDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSourceToDateTime.Location = new System.Drawing.Point(611, 20);
            this.dtpSourceToDateTime.Name = "dtpSourceToDateTime";
            this.dtpSourceToDateTime.RightToLeftLayout = true;
            this.dtpSourceToDateTime.ShowCheckBox = true;
            this.dtpSourceToDateTime.Size = new System.Drawing.Size(214, 24);
            this.dtpSourceToDateTime.TabIndex = 1;
            // 
            // txtCarNo
            // 
            this.txtCarNo.Location = new System.Drawing.Point(199, 88);
            this.txtCarNo.Name = "txtCarNo";
            this.txtCarNo.Size = new System.Drawing.Size(250, 24);
            this.txtCarNo.TabIndex = 5;
            // 
            // txtProjectName
            // 
            this.txtProjectName.Location = new System.Drawing.Point(611, 88);
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(250, 24);
            this.txtProjectName.TabIndex = 6;
            // 
            // txtExecutingCompany
            // 
            this.txtExecutingCompany.Location = new System.Drawing.Point(199, 125);
            this.txtExecutingCompany.Name = "txtExecutingCompany";
            this.txtExecutingCompany.Size = new System.Drawing.Size(250, 24);
            this.txtExecutingCompany.TabIndex = 7;
            // 
            // txtTransportContractor
            // 
            this.txtTransportContractor.Location = new System.Drawing.Point(611, 125);
            this.txtTransportContractor.Name = "txtTransportContractor";
            this.txtTransportContractor.Size = new System.Drawing.Size(250, 24);
            this.txtTransportContractor.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(55, 92);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 17);
            this.label9.TabIndex = 28;
            this.label9.Text = "رقم السيارة";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(467, 92);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 17);
            this.label8.TabIndex = 27;
            this.label8.Text = "اسم المشروع";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(55, 125);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 17);
            this.label7.TabIndex = 26;
            this.label7.Text = "الشركة المنفذة";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(467, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 17);
            this.label6.TabIndex = 25;
            this.label6.Text = "مقاول النقل";
            // 
            // btnDisplayData
            // 
            this.btnDisplayData.Location = new System.Drawing.Point(360, 164);
            this.btnDisplayData.Name = "btnDisplayData";
            this.btnDisplayData.Size = new System.Drawing.Size(122, 30);
            this.btnDisplayData.TabIndex = 29;
            this.btnDisplayData.Text = "عرض البيانات";
            this.btnDisplayData.UseVisualStyleBackColor = true;
            this.btnDisplayData.Click += new System.EventHandler(this.btnDisplayData_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(545, 164);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 30);
            this.btnPrint.TabIndex = 29;
            this.btnPrint.Text = "طباعة";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // dgvCarsActions
            // 
            this.dgvCarsActions.AllowUserToAddRows = false;
            this.dgvCarsActions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarsActions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CarNo,
            this.SourceActionDate,
            this.SourceImage,
            this.SourceImageValue,
            this.TargetActionDate,
            this.TargetImage,
            this.TargetImageValue,
            this.Duration});
            this.dgvCarsActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvCarsActions.Location = new System.Drawing.Point(0, 205);
            this.dgvCarsActions.Name = "dgvCarsActions";
            this.dgvCarsActions.RowHeadersVisible = false;
            this.dgvCarsActions.RowHeadersWidth = 51;
            this.dgvCarsActions.RowTemplate.Height = 100;
            this.dgvCarsActions.Size = new System.Drawing.Size(1084, 480);
            this.dgvCarsActions.TabIndex = 30;
            this.dgvCarsActions.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCarsActions_CellFormatting);
            this.dgvCarsActions.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCarsActions_CellMouseDoubleClick);
            // 
            // CarNo
            // 
            this.CarNo.DataPropertyName = "CarNo";
            this.CarNo.HeaderText = "رقم السيارة";
            this.CarNo.MinimumWidth = 6;
            this.CarNo.Name = "CarNo";
            this.CarNo.Width = 125;
            // 
            // SourceActionDate
            // 
            this.SourceActionDate.DataPropertyName = "SourceActionDate";
            this.SourceActionDate.HeaderText = "تاريخ التحميل";
            this.SourceActionDate.MinimumWidth = 6;
            this.SourceActionDate.Name = "SourceActionDate";
            this.SourceActionDate.Width = 125;
            // 
            // SourceImage
            // 
            this.SourceImage.DataPropertyName = "SourceImage";
            this.SourceImage.HeaderText = "مسار صورة التحميل";
            this.SourceImage.MinimumWidth = 6;
            this.SourceImage.Name = "SourceImage";
            this.SourceImage.Visible = false;
            this.SourceImage.Width = 125;
            // 
            // SourceImageValue
            // 
            this.SourceImageValue.DataPropertyName = "SourceImageValue";
            this.SourceImageValue.HeaderText = "صورة التحميل";
            this.SourceImageValue.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.SourceImageValue.MinimumWidth = 6;
            this.SourceImageValue.Name = "SourceImageValue";
            this.SourceImageValue.Width = 250;
            // 
            // TargetActionDate
            // 
            this.TargetActionDate.DataPropertyName = "TargetActionDate";
            this.TargetActionDate.HeaderText = "تاريخ التفريغ";
            this.TargetActionDate.MinimumWidth = 6;
            this.TargetActionDate.Name = "TargetActionDate";
            this.TargetActionDate.Width = 125;
            // 
            // TargetImage
            // 
            this.TargetImage.DataPropertyName = "TargetImage";
            this.TargetImage.HeaderText = "مسار صورة التفريغ";
            this.TargetImage.MinimumWidth = 6;
            this.TargetImage.Name = "TargetImage";
            this.TargetImage.Visible = false;
            this.TargetImage.Width = 125;
            // 
            // TargetImageValue
            // 
            this.TargetImageValue.DataPropertyName = "TargetImageValue";
            this.TargetImageValue.HeaderText = "صورة التفريغ";
            this.TargetImageValue.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.TargetImageValue.MinimumWidth = 6;
            this.TargetImageValue.Name = "TargetImageValue";
            this.TargetImageValue.Width = 250;
            // 
            // Duration
            // 
            this.Duration.DataPropertyName = "Duration";
            this.Duration.HeaderText = "وقت الرحلة";
            this.Duration.MinimumWidth = 6;
            this.Duration.Name = "Duration";
            this.Duration.Width = 125;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(467, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 17);
            this.label3.TabIndex = 32;
            this.label3.Text = "إلى تاريخ تحميل";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(55, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 17);
            this.label4.TabIndex = 33;
            this.label4.Text = "من تاريخ تحميل";
            // 
            // dtpTargetToDateTime
            // 
            this.dtpTargetToDateTime.Checked = false;
            this.dtpTargetToDateTime.CustomFormat = "yyyy-MM-dd hh:mm:ss tt";
            this.dtpTargetToDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTargetToDateTime.Location = new System.Drawing.Point(611, 54);
            this.dtpTargetToDateTime.Name = "dtpTargetToDateTime";
            this.dtpTargetToDateTime.RightToLeftLayout = true;
            this.dtpTargetToDateTime.ShowCheckBox = true;
            this.dtpTargetToDateTime.Size = new System.Drawing.Size(214, 24);
            this.dtpTargetToDateTime.TabIndex = 4;
            // 
            // dtpTargetFromDateTime
            // 
            this.dtpTargetFromDateTime.Checked = false;
            this.dtpTargetFromDateTime.CustomFormat = "yyyy-MM-dd hh:mm:ss tt";
            this.dtpTargetFromDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTargetFromDateTime.Location = new System.Drawing.Point(199, 55);
            this.dtpTargetFromDateTime.Name = "dtpTargetFromDateTime";
            this.dtpTargetFromDateTime.RightToLeftLayout = true;
            this.dtpTargetFromDateTime.ShowCheckBox = true;
            this.dtpTargetFromDateTime.Size = new System.Drawing.Size(214, 24);
            this.dtpTargetFromDateTime.TabIndex = 3;
            // 
            // frmCarsActionsReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.ClientSize = new System.Drawing.Size(1084, 685);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpTargetToDateTime);
            this.Controls.Add(this.dtpTargetFromDateTime);
            this.Controls.Add(this.dgvCarsActions);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDisplayData);
            this.Controls.Add(this.txtCarNo);
            this.Controls.Add(this.txtProjectName);
            this.Controls.Add(this.txtExecutingCompany);
            this.Controls.Add(this.txtTransportContractor);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpSourceToDateTime);
            this.Controls.Add(this.dtpSourceFromDateTime);
            this.Name = "frmCarsActionsReport";
            this.Text = "مراقبة السيارات - حركات السيارات";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarsActions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpSourceFromDateTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpSourceToDateTime;
        private System.Windows.Forms.TextBox txtCarNo;
        private System.Windows.Forms.TextBox txtProjectName;
        private System.Windows.Forms.TextBox txtExecutingCompany;
        private System.Windows.Forms.TextBox txtTransportContractor;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnDisplayData;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.DataGridView dgvCarsActions;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTargetToDateTime;
        private System.Windows.Forms.DateTimePicker dtpTargetFromDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn CarNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SourceActionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn SourceImage;
        private System.Windows.Forms.DataGridViewImageColumn SourceImageValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn TargetActionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn TargetImage;
        private System.Windows.Forms.DataGridViewImageColumn TargetImageValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn Duration;
    }
}
