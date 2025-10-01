using System.Drawing;
using System.Windows.Forms;

namespace CarsMonitoring
{
    partial class frmLocation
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
            this.lblLocationName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtLocationName = new System.Windows.Forms.TextBox();
            this.txtBoardIPAddress = new System.Windows.Forms.TextBox();
            this.txtBoardSerialPortNo = new System.Windows.Forms.TextBox();
            this.txtBoardSerialNo = new System.Windows.Forms.TextBox();
            this.txtBoardComminucationPassword = new System.Windows.Forms.TextBox();
            this.txtBoardDomainName = new System.Windows.Forms.TextBox();
            this.txtNoOfGates = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.rdbtnSource = new System.Windows.Forms.RadioButton();
            this.rdbtnDestination = new System.Windows.Forms.RadioButton();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.errprovLocations = new System.Windows.Forms.ErrorProvider(this.components);
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtCameraIPAddress = new System.Windows.Forms.TextBox();
            this.txtCameraUserName = new System.Windows.Forms.TextBox();
            this.txtCameraPassword = new System.Windows.Forms.TextBox();
            this.txtCameraUrl = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.errprovLocations)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLocationName
            // 
            this.lblLocationName.AutoSize = true;
            this.lblLocationName.Location = new System.Drawing.Point(36, 44);
            this.lblLocationName.Name = "lblLocationName";
            this.lblLocationName.Size = new System.Drawing.Size(75, 17);
            this.lblLocationName.TabIndex = 0;
            this.lblLocationName.Text = "اسم الموقع";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(36, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "عنوان اللوحة (IP Address)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(35, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "رقم منفذ اللوحة (Port No)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(36, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 17);
            this.label4.TabIndex = 0;
            this.label4.Text = "سيريال اللوحة";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(36, 200);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "كلمة المرور للوحة";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(36, 239);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(215, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "اسم مجال الشبكة (Domain Name)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(36, 278);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 17);
            this.label6.TabIndex = 0;
            this.label6.Text = "عدد الأبواب";
            // 
            // txtLocationName
            // 
            this.txtLocationName.Location = new System.Drawing.Point(313, 40);
            this.txtLocationName.Name = "txtLocationName";
            this.txtLocationName.Size = new System.Drawing.Size(247, 24);
            this.txtLocationName.TabIndex = 0;
            // 
            // txtBoardIPAddress
            // 
            this.txtBoardIPAddress.Location = new System.Drawing.Point(313, 79);
            this.txtBoardIPAddress.Name = "txtBoardIPAddress";
            this.txtBoardIPAddress.Size = new System.Drawing.Size(247, 24);
            this.txtBoardIPAddress.TabIndex = 1;
            // 
            // txtBoardSerialPortNo
            // 
            this.txtBoardSerialPortNo.Location = new System.Drawing.Point(313, 118);
            this.txtBoardSerialPortNo.Name = "txtBoardSerialPortNo";
            this.txtBoardSerialPortNo.Size = new System.Drawing.Size(247, 24);
            this.txtBoardSerialPortNo.TabIndex = 2;
            // 
            // txtBoardSerialNo
            // 
            this.txtBoardSerialNo.Location = new System.Drawing.Point(313, 157);
            this.txtBoardSerialNo.Name = "txtBoardSerialNo";
            this.txtBoardSerialNo.Size = new System.Drawing.Size(247, 24);
            this.txtBoardSerialNo.TabIndex = 3;
            // 
            // txtBoardComminucationPassword
            // 
            this.txtBoardComminucationPassword.Location = new System.Drawing.Point(313, 196);
            this.txtBoardComminucationPassword.Name = "txtBoardComminucationPassword";
            this.txtBoardComminucationPassword.Size = new System.Drawing.Size(247, 24);
            this.txtBoardComminucationPassword.TabIndex = 4;
            // 
            // txtBoardDomainName
            // 
            this.txtBoardDomainName.Location = new System.Drawing.Point(313, 235);
            this.txtBoardDomainName.Name = "txtBoardDomainName";
            this.txtBoardDomainName.Size = new System.Drawing.Size(247, 24);
            this.txtBoardDomainName.TabIndex = 5;
            // 
            // txtNoOfGates
            // 
            this.txtNoOfGates.Location = new System.Drawing.Point(313, 274);
            this.txtNoOfGates.Name = "txtNoOfGates";
            this.txtNoOfGates.Size = new System.Drawing.Size(247, 24);
            this.txtNoOfGates.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(38, 473);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 17);
            this.label7.TabIndex = 0;
            this.label7.Text = "نوع الموقع";
            // 
            // rdbtnSource
            // 
            this.rdbtnSource.AutoSize = true;
            this.rdbtnSource.Checked = true;
            this.rdbtnSource.Location = new System.Drawing.Point(313, 471);
            this.rdbtnSource.Name = "rdbtnSource";
            this.rdbtnSource.Size = new System.Drawing.Size(67, 21);
            this.rdbtnSource.TabIndex = 11;
            this.rdbtnSource.TabStop = true;
            this.rdbtnSource.Text = "تحميل";
            this.rdbtnSource.UseVisualStyleBackColor = true;
            // 
            // rdbtnDestination
            // 
            this.rdbtnDestination.AutoSize = true;
            this.rdbtnDestination.Location = new System.Drawing.Point(428, 471);
            this.rdbtnDestination.Name = "rdbtnDestination";
            this.rdbtnDestination.Size = new System.Drawing.Size(58, 21);
            this.rdbtnDestination.TabIndex = 12;
            this.rdbtnDestination.Text = "تفريغ";
            this.rdbtnDestination.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(198, 513);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(94, 29);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(340, 513);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(94, 29);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // errprovLocations
            // 
            this.errprovLocations.ContainerControl = this;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(36, 317);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(160, 17);
            this.label8.TabIndex = 11;
            this.label8.Text = "عنوان الكاميرا (IP Address)";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(36, 356);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(146, 17);
            this.label9.TabIndex = 12;
            this.label9.Text = "اسم المستخدم للكاميرا";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(36, 395);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(119, 17);
            this.label10.TabIndex = 13;
            this.label10.Text = "كلمة المرور للكاميرا";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(38, 434);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(73, 17);
            this.label11.TabIndex = 14;
            this.label11.Text = "رابط الكاميرا";
            // 
            // txtCameraIPAddress
            // 
            this.txtCameraIPAddress.Location = new System.Drawing.Point(313, 313);
            this.txtCameraIPAddress.Name = "txtCameraIPAddress";
            this.txtCameraIPAddress.Size = new System.Drawing.Size(247, 24);
            this.txtCameraIPAddress.TabIndex = 7;
            // 
            // txtCameraUserName
            // 
            this.txtCameraUserName.Location = new System.Drawing.Point(313, 352);
            this.txtCameraUserName.Name = "txtCameraUserName";
            this.txtCameraUserName.Size = new System.Drawing.Size(247, 24);
            this.txtCameraUserName.TabIndex = 8;
            // 
            // txtCameraPassword
            // 
            this.txtCameraPassword.Location = new System.Drawing.Point(313, 391);
            this.txtCameraPassword.Name = "txtCameraPassword";
            this.txtCameraPassword.Size = new System.Drawing.Size(247, 24);
            this.txtCameraPassword.TabIndex = 9;
            // 
            // txtCameraUrl
            // 
            this.txtCameraUrl.Location = new System.Drawing.Point(313, 430);
            this.txtCameraUrl.Name = "txtCameraUrl";
            this.txtCameraUrl.Size = new System.Drawing.Size(247, 24);
            this.txtCameraUrl.TabIndex = 10;
            // 
            // frmLocation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 555);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.rdbtnDestination);
            this.Controls.Add(this.rdbtnSource);
            this.Controls.Add(this.txtCameraUrl);
            this.Controls.Add(this.txtCameraPassword);
            this.Controls.Add(this.txtCameraUserName);
            this.Controls.Add(this.txtCameraIPAddress);
            this.Controls.Add(this.txtNoOfGates);
            this.Controls.Add(this.txtBoardDomainName);
            this.Controls.Add(this.txtBoardComminucationPassword);
            this.Controls.Add(this.txtBoardSerialNo);
            this.Controls.Add(this.txtBoardSerialPortNo);
            this.Controls.Add(this.txtBoardIPAddress);
            this.Controls.Add(this.txtLocationName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblLocationName);
            this.Name = "frmLocation";
            this.Text = "مراقبة السيارات - الموقع";
            this.Load += new System.EventHandler(this.frmLocation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errprovLocations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label4;
        private Label label3;
        private Label label2;
        private Label lblLocationName;
        private Label label5;
        private Label label1;
        private Label label6;
        private TextBox txtNoOfGates;
        private TextBox txtBoardDomainName;
        private TextBox txtBoardComminucationPassword;
        private TextBox txtBoardSerialNo;
        private TextBox txtBoardSerialPortNo;
        private TextBox txtBoardIPAddress;
        private TextBox txtLocationName;
        private Label label7;
        private RadioButton rdbtnDestination;
        private RadioButton rdbtnSource;
        private Button btnCancel;
        private Button btnSave;
        private ErrorProvider errprovLocations;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label11;
        private TextBox txtCameraPassword;
        private TextBox txtCameraUserName;
        private TextBox txtCameraIPAddress;
        private TextBox txtCameraUrl;
    }
}
