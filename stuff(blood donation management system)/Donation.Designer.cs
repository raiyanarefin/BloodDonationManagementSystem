namespace stuff_blood_donation_management_system_
{
	partial class Donation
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
			this.dgvDonation = new System.Windows.Forms.DataGridView();
			this.btnClear = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.lblUnit = new System.Windows.Forms.Label();
			this.lblSearch = new System.Windows.Forms.Label();
			this.lblDate = new System.Windows.Forms.Label();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.txtUnit = new System.Windows.Forms.TextBox();
			this.lblStaff = new System.Windows.Forms.Label();
			this.lblDonor = new System.Windows.Forms.Label();
			this.lblTitle = new System.Windows.Forms.Label();
			this.dtDonation = new System.Windows.Forms.DateTimePicker();
			this.panelTop = new System.Windows.Forms.Panel();
			this.txtStaff = new System.Windows.Forms.TextBox();
			this.txtDonor = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvDonation)).BeginInit();
			this.panelTop.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvDonation
			// 
			this.dgvDonation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvDonation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDonation.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvDonation.Location = new System.Drawing.Point(0, 603);
			this.dgvDonation.Name = "dgvDonation";
			this.dgvDonation.ReadOnly = true;
			this.dgvDonation.RowHeadersWidth = 51;
			this.dgvDonation.RowTemplate.Height = 24;
			this.dgvDonation.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvDonation.Size = new System.Drawing.Size(1204, 275);
			this.dgvDonation.TabIndex = 56;
			this.dgvDonation.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDonation_CellClick);
			// 
			// btnClear
			// 
			this.btnClear.AutoSize = true;
			this.btnClear.BackColor = System.Drawing.Color.Firebrick;
			this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClear.ForeColor = System.Drawing.Color.White;
			this.btnClear.Location = new System.Drawing.Point(958, 482);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(93, 37);
			this.btnClear.TabIndex = 55;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = false;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.AutoSize = true;
			this.btnDelete.BackColor = System.Drawing.Color.Firebrick;
			this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDelete.ForeColor = System.Drawing.Color.White;
			this.btnDelete.Location = new System.Drawing.Point(621, 472);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(93, 37);
			this.btnDelete.TabIndex = 54;
			this.btnDelete.Text = "Delete";
			this.btnDelete.UseVisualStyleBackColor = false;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.AutoSize = true;
			this.btnUpdate.BackColor = System.Drawing.Color.Firebrick;
			this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnUpdate.ForeColor = System.Drawing.Color.White;
			this.btnUpdate.Location = new System.Drawing.Point(324, 472);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(93, 37);
			this.btnUpdate.TabIndex = 53;
			this.btnUpdate.Text = "Update";
			this.btnUpdate.UseVisualStyleBackColor = false;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.AutoSize = true;
			this.btnAdd.BackColor = System.Drawing.Color.Firebrick;
			this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAdd.ForeColor = System.Drawing.Color.White;
			this.btnAdd.Location = new System.Drawing.Point(78, 472);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(93, 37);
			this.btnAdd.TabIndex = 52;
			this.btnAdd.Text = "Add";
			this.btnAdd.UseVisualStyleBackColor = false;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// lblUnit
			// 
			this.lblUnit.AutoSize = true;
			this.lblUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblUnit.Location = new System.Drawing.Point(212, 332);
			this.lblUnit.Name = "lblUnit";
			this.lblUnit.Size = new System.Drawing.Size(147, 20);
			this.lblUnit.TabIndex = 49;
			this.lblUnit.Text = "Units Donated  :";
			// 
			// lblSearch
			// 
			this.lblSearch.AutoSize = true;
			this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblSearch.Location = new System.Drawing.Point(212, 384);
			this.lblSearch.Name = "lblSearch";
			this.lblSearch.Size = new System.Drawing.Size(143, 20);
			this.lblSearch.TabIndex = 45;
			this.lblSearch.Text = "Search Donor  :";
			// 
			// lblDate
			// 
			this.lblDate.AutoSize = true;
			this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDate.Location = new System.Drawing.Point(212, 276);
			this.lblDate.Name = "lblDate";
			this.lblDate.Size = new System.Drawing.Size(142, 20);
			this.lblDate.TabIndex = 43;
			this.lblDate.Text = "Donation Date :";
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(375, 382);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(287, 22);
			this.txtSearch.TabIndex = 40;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// txtUnit
			// 
			this.txtUnit.Location = new System.Drawing.Point(375, 330);
			this.txtUnit.Name = "txtUnit";
			this.txtUnit.Size = new System.Drawing.Size(287, 22);
			this.txtUnit.TabIndex = 39;
			// 
			// lblStaff
			// 
			this.lblStaff.AutoSize = true;
			this.lblStaff.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblStaff.Location = new System.Drawing.Point(294, 228);
			this.lblStaff.Name = "lblStaff";
			this.lblStaff.Size = new System.Drawing.Size(61, 20);
			this.lblStaff.TabIndex = 37;
			this.lblStaff.Text = "Staff :";
			this.lblStaff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblDonor
			// 
			this.lblDonor.AutoSize = true;
			this.lblDonor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDonor.Location = new System.Drawing.Point(229, 188);
			this.lblDonor.Name = "lblDonor";
			this.lblDonor.Size = new System.Drawing.Size(126, 20);
			this.lblDonor.TabIndex = 36;
			this.lblDonor.Text = "Donor Name :";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.BackColor = System.Drawing.Color.Transparent;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.lblTitle.Location = new System.Drawing.Point(199, 38);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(812, 69);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "DONATION MANAGEMENT";
			this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// dtDonation
			// 
			this.dtDonation.Location = new System.Drawing.Point(375, 274);
			this.dtDonation.Name = "dtDonation";
			this.dtDonation.Size = new System.Drawing.Size(287, 22);
			this.dtDonation.TabIndex = 44;
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.DarkRed;
			this.panelTop.Controls.Add(this.lblTitle);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1204, 147);
			this.panelTop.TabIndex = 35;
			// 
			// txtStaff
			// 
			this.txtStaff.Location = new System.Drawing.Point(375, 226);
			this.txtStaff.Name = "txtStaff";
			this.txtStaff.Size = new System.Drawing.Size(287, 22);
			this.txtStaff.TabIndex = 60;
			// 
			// txtDonor
			// 
			this.txtDonor.Location = new System.Drawing.Point(375, 188);
			this.txtDonor.Name = "txtDonor";
			this.txtDonor.Size = new System.Drawing.Size(287, 22);
			this.txtDonor.TabIndex = 61;
			// 
			// Donation
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SaddleBrown;
			this.ClientSize = new System.Drawing.Size(1204, 878);
			this.Controls.Add(this.txtDonor);
			this.Controls.Add(this.txtStaff);
			this.Controls.Add(this.dgvDonation);
			this.Controls.Add(this.lblDonor);
			this.Controls.Add(this.btnClear);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.lblUnit);
			this.Controls.Add(this.lblSearch);
			this.Controls.Add(this.lblDate);
			this.Controls.Add(this.txtSearch);
			this.Controls.Add(this.txtUnit);
			this.Controls.Add(this.lblStaff);
			this.Controls.Add(this.dtDonation);
			this.Controls.Add(this.panelTop);
			this.Name = "Donation";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Donation";
			this.Load += new System.EventHandler(this.Donation_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvDonation)).EndInit();
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvDonation;
		private System.Windows.Forms.Button btnClear;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Label lblUnit;
		private System.Windows.Forms.Label lblSearch;
		private System.Windows.Forms.Label lblDate;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.TextBox txtUnit;
		private System.Windows.Forms.Label lblStaff;
		private System.Windows.Forms.Label lblDonor;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.DateTimePicker dtDonation;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.TextBox txtStaff;
		private System.Windows.Forms.TextBox txtDonor;
	}
}