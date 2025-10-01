using System.Drawing;
using System.Windows.Forms;

namespace CarsMonitoring
{
    partial class frmCar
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpContractBeginDate = new System.Windows.Forms.DateTimePicker();
            this.dtpContractEndDate = new System.Windows.Forms.DateTimePicker();
            this.txtPayLoad = new System.Windows.Forms.TextBox();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.txtTransportContractor = new System.Windows.Forms.TextBox();
            this.txtExecutingCompany = new System.Windows.Forms.TextBox();
            this.txtProjectName = new System.Windows.Forms.TextBox();
            this.txtCarNo = new System.Windows.Forms.TextBox();
            this.txtCardNo = new System.Windows.Forms.TextBox();
            this.errprovCars = new System.Windows.Forms.ErrorProvider(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.picbxCarImage = new System.Windows.Forms.PictureBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtCarColor = new System.Windows.Forms.TextBox();
            this.lblCarImage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errprovCars)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbxCarImage)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(342, 373);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(94, 29);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(182, 373);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(94, 29);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 17);
            this.label1.TabIndex = 13;
            this.label1.Text = "رقم الكارت";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 282);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 17);
            this.label3.TabIndex = 15;
            this.label3.Text = "تاريخ بداية التعاقد";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 217);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 17);
            this.label4.TabIndex = 16;
            this.label4.Text = "الحمولة";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 17);
            this.label5.TabIndex = 17;
            this.label5.Text = "اسم السائق";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 153);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 17);
            this.label6.TabIndex = 18;
            this.label6.Text = "مقاول النقل";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 121);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 17);
            this.label7.TabIndex = 19;
            this.label7.Text = "الشركة المنفذة";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 89);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 17);
            this.label8.TabIndex = 20;
            this.label8.Text = "اسم المشروع";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 17);
            this.label9.TabIndex = 21;
            this.label9.Text = "رقم السيارة";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(12, 312);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(108, 17);
            this.label10.TabIndex = 22;
            this.label10.Text = "تاريخ نهاية التعاقد";
            // 
            // dtpContractBeginDate
            // 
            this.dtpContractBeginDate.Location = new System.Drawing.Point(156, 278);
            this.dtpContractBeginDate.Name = "dtpContractBeginDate";
            this.dtpContractBeginDate.RightToLeftLayout = true;
            this.dtpContractBeginDate.Size = new System.Drawing.Size(250, 24);
            this.dtpContractBeginDate.TabIndex = 23;
            // 
            // dtpContractEndDate
            // 
            this.dtpContractEndDate.Location = new System.Drawing.Point(156, 308);
            this.dtpContractEndDate.Name = "dtpContractEndDate";
            this.dtpContractEndDate.RightToLeftLayout = true;
            this.dtpContractEndDate.Size = new System.Drawing.Size(250, 24);
            this.dtpContractEndDate.TabIndex = 23;
            // 
            // txtPayLoad
            // 
            this.txtPayLoad.Location = new System.Drawing.Point(156, 214);
            this.txtPayLoad.Name = "txtPayLoad";
            this.txtPayLoad.Size = new System.Drawing.Size(250, 24);
            this.txtPayLoad.TabIndex = 24;
            // 
            // txtDriverName
            // 
            this.txtDriverName.Location = new System.Drawing.Point(156, 182);
            this.txtDriverName.Name = "txtDriverName";
            this.txtDriverName.Size = new System.Drawing.Size(250, 24);
            this.txtDriverName.TabIndex = 24;
            // 
            // txtTransportContractor
            // 
            this.txtTransportContractor.Location = new System.Drawing.Point(156, 153);
            this.txtTransportContractor.Name = "txtTransportContractor";
            this.txtTransportContractor.Size = new System.Drawing.Size(250, 24);
            this.txtTransportContractor.TabIndex = 24;
            // 
            // txtExecutingCompany
            // 
            this.txtExecutingCompany.Location = new System.Drawing.Point(156, 121);
            this.txtExecutingCompany.Name = "txtExecutingCompany";
            this.txtExecutingCompany.Size = new System.Drawing.Size(250, 24);
            this.txtExecutingCompany.TabIndex = 24;
            // 
            // txtProjectName
            // 
            this.txtProjectName.Location = new System.Drawing.Point(156, 89);
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(250, 24);
            this.txtProjectName.TabIndex = 24;
            // 
            // txtCarNo
            // 
            this.txtCarNo.Location = new System.Drawing.Point(156, 57);
            this.txtCarNo.Name = "txtCarNo";
            this.txtCarNo.Size = new System.Drawing.Size(250, 24);
            this.txtCarNo.TabIndex = 24;
            // 
            // txtCardNo
            // 
            this.txtCardNo.Location = new System.Drawing.Point(156, 25);
            this.txtCardNo.Name = "txtCardNo";
            this.txtCardNo.Size = new System.Drawing.Size(250, 24);
            this.txtCardNo.TabIndex = 24;
            // 
            // errprovCars
            // 
            this.errprovCars.ContainerControl = this;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 343);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 17);
            this.label2.TabIndex = 22;
            this.label2.Text = "صورة السيارة";
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(156, 337);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(94, 29);
            this.btnBrowse.TabIndex = 11;
            this.btnBrowse.Text = "استعراض";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // picbxCarImage
            // 
            this.picbxCarImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picbxCarImage.Location = new System.Drawing.Point(412, 25);
            this.picbxCarImage.Name = "picbxCarImage";
            this.picbxCarImage.Size = new System.Drawing.Size(223, 224);
            this.picbxCarImage.TabIndex = 25;
            this.picbxCarImage.TabStop = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 249);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(74, 17);
            this.label11.TabIndex = 16;
            this.label11.Text = "لون السيارة";
            // 
            // txtCarColor
            // 
            this.txtCarColor.Location = new System.Drawing.Point(156, 245);
            this.txtCarColor.Name = "txtCarColor";
            this.txtCarColor.Size = new System.Drawing.Size(250, 24);
            this.txtCarColor.TabIndex = 24;
            // 
            // lblCarImage
            // 
            this.lblCarImage.AutoSize = true;
            this.lblCarImage.Location = new System.Drawing.Point(256, 343);
            this.lblCarImage.Name = "lblCarImage";
            this.lblCarImage.Size = new System.Drawing.Size(0, 17);
            this.lblCarImage.TabIndex = 22;
            this.lblCarImage.Visible = false;
            // 
            // frmCar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(647, 424);
            this.Controls.Add(this.picbxCarImage);
            this.Controls.Add(this.txtCardNo);
            this.Controls.Add(this.txtCarNo);
            this.Controls.Add(this.txtProjectName);
            this.Controls.Add(this.txtExecutingCompany);
            this.Controls.Add(this.txtTransportContractor);
            this.Controls.Add(this.txtDriverName);
            this.Controls.Add(this.txtCarColor);
            this.Controls.Add(this.txtPayLoad);
            this.Controls.Add(this.dtpContractEndDate);
            this.Controls.Add(this.dtpContractBeginDate);
            this.Controls.Add(this.lblCarImage);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnSave);
            this.Name = "frmCar";
            this.Text = "مراقبة السيارات - تسجيل سيارة جديدة";
            this.Load += new System.EventHandler(this.frmCar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errprovCars)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbxCarImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnCancel;
        private Button btnSave;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private DateTimePicker dtpContractBeginDate;
        private DateTimePicker dtpContractEndDate;
        private TextBox txtPayLoad;
        private TextBox txtDriverName;
        private TextBox txtTransportContractor;
        private TextBox txtExecutingCompany;
        private TextBox txtProjectName;
        private TextBox txtCarNo;
        private TextBox txtCardNo;
        private ErrorProvider errprovCars;
        private Label label2;
        private Button btnBrowse;
        private PictureBox picbxCarImage;
        private TextBox txtCarColor;
        private Label label11;
        private Label lblCarImage;
    }
}
