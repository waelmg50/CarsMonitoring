namespace CarsMonitoring
{
    partial class frmEventLog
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
            this.dgvRefusedCards = new System.Windows.Forms.DataGridView();
            this.EventTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefusionCause = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CardNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRefusedCards)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRefusedCards
            // 
            this.dgvRefusedCards.AllowUserToAddRows = false;
            this.dgvRefusedCards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRefusedCards.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EventTime,
            this.RefusionCause,
            this.CardNo});
            this.dgvRefusedCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRefusedCards.Location = new System.Drawing.Point(0, 0);
            this.dgvRefusedCards.Name = "dgvRefusedCards";
            this.dgvRefusedCards.RowHeadersVisible = false;
            this.dgvRefusedCards.RowHeadersWidth = 51;
            this.dgvRefusedCards.RowTemplate.Height = 26;
            this.dgvRefusedCards.Size = new System.Drawing.Size(509, 344);
            this.dgvRefusedCards.TabIndex = 0;
            // 
            // EventTime
            // 
            this.EventTime.DataPropertyName = "EventTime";
            this.EventTime.HeaderText = "التاريخ";
            this.EventTime.MinimumWidth = 6;
            this.EventTime.Name = "EventTime";
            this.EventTime.ReadOnly = true;
            this.EventTime.Width = 125;
            // 
            // RefusionCause
            // 
            this.RefusionCause.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.RefusionCause.DataPropertyName = "RefusionCause";
            this.RefusionCause.HeaderText = "ملاحظات";
            this.RefusionCause.MinimumWidth = 6;
            this.RefusionCause.Name = "RefusionCause";
            this.RefusionCause.ReadOnly = true;
            // 
            // CardNo
            // 
            this.CardNo.DataPropertyName = "CardNo";
            this.CardNo.HeaderText = "رقم الكارت";
            this.CardNo.MinimumWidth = 6;
            this.CardNo.Name = "CardNo";
            this.CardNo.ReadOnly = true;
            this.CardNo.Width = 125;
            // 
            // frmEventLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.ClientSize = new System.Drawing.Size(509, 344);
            this.ControlBox = false;
            this.Controls.Add(this.dgvRefusedCards);
            this.Name = "frmEventLog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "مراقبة السيارات - سجل الحركات";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRefusedCards)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridViewTextBoxColumn EventTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefusionCause;
        private System.Windows.Forms.DataGridViewTextBoxColumn CardNo;
        public System.Windows.Forms.DataGridView dgvRefusedCards;
    }
}
