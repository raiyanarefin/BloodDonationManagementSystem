namespace stuff_blood_donation_management_system_
{
	partial class Reports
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
			this.dgvReport = new System.Windows.Forms.DataGridView();
			this.lblTitle = new System.Windows.Forms.Label();
			this.btnLoad = new System.Windows.Forms.Button();
			this.lblStaff = new System.Windows.Forms.Label();
			this.lblRequest = new System.Windows.Forms.Label();
			this.lblDonor = new System.Windows.Forms.Label();
			this.panelTop = new System.Windows.Forms.Panel();
			this.lblDonation = new System.Windows.Forms.Label();
			this.lblTotalDonor = new System.Windows.Forms.Label();
			this.lblTotalDonation = new System.Windows.Forms.Label();
			this.lblTotalRequest = new System.Windows.Forms.Label();
			this.lblTotalStaff = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
			this.panelTop.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvReport
			// 
			this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvReport.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvReport.Location = new System.Drawing.Point(0, 509);
			this.dgvReport.Name = "dgvReport";
			this.dgvReport.RowHeadersWidth = 51;
			this.dgvReport.RowTemplate.Height = 24;
			this.dgvReport.Size = new System.Drawing.Size(1275, 197);
			this.dgvReport.TabIndex = 44;
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.BackColor = System.Drawing.Color.Transparent;
			this.lblTitle.Cursor = System.Windows.Forms.Cursors.Cross;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblTitle.Location = new System.Drawing.Point(360, 32);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(597, 69);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "SYSTEM REPORTS";
			// 
			// btnLoad
			// 
			this.btnLoad.AutoSize = true;
			this.btnLoad.BackColor = System.Drawing.Color.Firebrick;
			this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLoad.ForeColor = System.Drawing.Color.White;
			this.btnLoad.Location = new System.Drawing.Point(509, 448);
			this.btnLoad.Name = "btnLoad";
			this.btnLoad.Size = new System.Drawing.Size(141, 37);
			this.btnLoad.TabIndex = 45;
			this.btnLoad.Text = "Load Report";
			this.btnLoad.UseVisualStyleBackColor = false;
			this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
			// 
			// lblStaff
			// 
			this.lblStaff.AutoSize = true;
			this.lblStaff.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblStaff.Location = new System.Drawing.Point(396, 349);
			this.lblStaff.Name = "lblStaff";
			this.lblStaff.Size = new System.Drawing.Size(125, 25);
			this.lblStaff.TabIndex = 39;
			this.lblStaff.Text = "Total Stuff :";
			// 
			// lblRequest
			// 
			this.lblRequest.AutoSize = true;
			this.lblRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblRequest.Location = new System.Drawing.Point(351, 300);
			this.lblRequest.Name = "lblRequest";
			this.lblRequest.Size = new System.Drawing.Size(170, 25);
			this.lblRequest.TabIndex = 38;
			this.lblRequest.Text = "Total Requests :";
			// 
			// lblDonor
			// 
			this.lblDonor.AutoSize = true;
			this.lblDonor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDonor.Location = new System.Drawing.Point(390, 197);
			this.lblDonor.Name = "lblDonor";
			this.lblDonor.Size = new System.Drawing.Size(138, 25);
			this.lblDonor.TabIndex = 37;
			this.lblDonor.Text = "Total Donor :";
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.DarkRed;
			this.panelTop.Controls.Add(this.lblTitle);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1275, 148);
			this.panelTop.TabIndex = 35;
			// 
			// lblDonation
			// 
			this.lblDonation.AutoSize = true;
			this.lblDonation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDonation.Location = new System.Drawing.Point(351, 245);
			this.lblDonation.Name = "lblDonation";
			this.lblDonation.Size = new System.Drawing.Size(177, 25);
			this.lblDonation.TabIndex = 36;
			this.lblDonation.Text = "Total Donations :";
			// 
			// lblTotalDonor
			// 
			this.lblTotalDonor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblTotalDonor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalDonor.Location = new System.Drawing.Point(555, 197);
			this.lblTotalDonor.Name = "lblTotalDonor";
			this.lblTotalDonor.Size = new System.Drawing.Size(177, 25);
			this.lblTotalDonor.TabIndex = 49;
			this.lblTotalDonor.Text = "0";
			this.lblTotalDonor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTotalDonation
			// 
			this.lblTotalDonation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblTotalDonation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalDonation.Location = new System.Drawing.Point(555, 245);
			this.lblTotalDonation.Name = "lblTotalDonation";
			this.lblTotalDonation.Size = new System.Drawing.Size(177, 25);
			this.lblTotalDonation.TabIndex = 50;
			this.lblTotalDonation.Text = "0";
			this.lblTotalDonation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTotalRequest
			// 
			this.lblTotalRequest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblTotalRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalRequest.Location = new System.Drawing.Point(555, 300);
			this.lblTotalRequest.Name = "lblTotalRequest";
			this.lblTotalRequest.Size = new System.Drawing.Size(177, 25);
			this.lblTotalRequest.TabIndex = 51;
			this.lblTotalRequest.Text = "0";
			this.lblTotalRequest.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTotalStaff
			// 
			this.lblTotalStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblTotalStaff.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalStaff.Location = new System.Drawing.Point(555, 349);
			this.lblTotalStaff.Name = "lblTotalStaff";
			this.lblTotalStaff.Size = new System.Drawing.Size(177, 25);
			this.lblTotalStaff.TabIndex = 52;
			this.lblTotalStaff.Text = "0";
			this.lblTotalStaff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// Reports
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SaddleBrown;
			this.ClientSize = new System.Drawing.Size(1275, 706);
			this.Controls.Add(this.lblTotalStaff);
			this.Controls.Add(this.lblTotalRequest);
			this.Controls.Add(this.lblTotalDonation);
			this.Controls.Add(this.lblTotalDonor);
			this.Controls.Add(this.dgvReport);
			this.Controls.Add(this.btnLoad);
			this.Controls.Add(this.lblStaff);
			this.Controls.Add(this.lblRequest);
			this.Controls.Add(this.lblDonor);
			this.Controls.Add(this.panelTop);
			this.Controls.Add(this.lblDonation);
			this.Name = "Reports";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Reports";
			this.Load += new System.EventHandler(this.Reports_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvReport;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Button btnLoad;
		private System.Windows.Forms.Label lblStaff;
		private System.Windows.Forms.Label lblRequest;
		private System.Windows.Forms.Label lblDonor;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.Label lblDonation;
		private System.Windows.Forms.Label lblTotalDonor;
		private System.Windows.Forms.Label lblTotalDonation;
		private System.Windows.Forms.Label lblTotalRequest;
		private System.Windows.Forms.Label lblTotalStaff;
	}
}