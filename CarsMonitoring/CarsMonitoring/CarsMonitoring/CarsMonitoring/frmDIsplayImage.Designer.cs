namespace CarsMonitoring
{
    partial class frmDIsplayImage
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
            this.picbxImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picbxImage)).BeginInit();
            this.SuspendLayout();
            // 
            // picbxImage
            // 
            this.picbxImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picbxImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picbxImage.Location = new System.Drawing.Point(0, 0);
            this.picbxImage.Name = "picbxImage";
            this.picbxImage.Size = new System.Drawing.Size(782, 553);
            this.picbxImage.TabIndex = 0;
            this.picbxImage.TabStop = false;
            // 
            // frmDIsplayImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.picbxImage);
            this.Name = "frmDIsplayImage";
            this.Text = "مراقبة السيارات - عرض صورة السيارة";
            ((System.ComponentModel.ISupportInitialize)(this.picbxImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picbxImage;
    }
}