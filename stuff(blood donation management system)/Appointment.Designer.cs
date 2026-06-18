namespace stuff_blood_donation_management_system_
{
	partial class Appointment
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
			this.dgvAppointment = new System.Windows.Forms.DataGridView();
			this.btnClear = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.cmbBlood = new System.Windows.Forms.ComboBox();
			this.lblPhone = new System.Windows.Forms.Label();
			this.lblBlood = new System.Windows.Forms.Label();
			this.lblSearch = new System.Windows.Forms.Label();
			this.lblDate = new System.Windows.Forms.Label();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.txtPhone = new System.Windows.Forms.TextBox();
			this.txtDonor = new System.Windows.Forms.TextBox();
			this.lblDonor = new System.Windows.Forms.Label();
			this.lblTitle = new System.Windows.Forms.Label();
			this.dtAppointment = new System.Windows.Forms.DateTimePicker();
			this.panelTop = new System.Windows.Forms.Panel();
			this.cmbStatus = new System.Windows.Forms.ComboBox();
			this.lblStatus = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).BeginInit();
			this.panelTop.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvAppointment
			// 
			this.dgvAppointment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvAppointment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvAppointment.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvAppointment.Location = new System.Drawing.Point(0, 613);
			this.dgvAppointment.Name = "dgvAppointment";
			this.dgvAppointment.ReadOnly = true;
			this.dgvAppointment.RowHeadersWidth = 51;
			this.dgvAppointment.RowTemplate.Height = 24;
			this.dgvAppointment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvAppointment.Size = new System.Drawing.Size(1182, 240);
			this.dgvAppointment.TabIndex = 56;
			this.dgvAppointment.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointment_CellClick);
			// 
			// btnClear
			// 
			this.btnClear.AutoSize = true;
			this.btnClear.BackColor = System.Drawing.Color.Firebrick;
			this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClear.ForeColor = System.Drawing.Color.White;
			this.btnClear.Location = new System.Drawing.Point(998, 504);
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
			this.btnDelete.Location = new System.Drawing.Point(720, 495);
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
			this.btnUpdate.Location = new System.Drawing.Point(399, 495);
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
			this.btnAdd.Location = new System.Drawing.Point(129, 495);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(93, 37);
			this.btnAdd.TabIndex = 52;
			this.btnAdd.Text = "Add";
			this.btnAdd.UseVisualStyleBackColor = false;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// cmbBlood
			// 
			this.cmbBlood.FormattingEnabled = true;
			this.cmbBlood.Location = new System.Drawing.Point(432, 264);
			this.cmbBlood.Name = "cmbBlood";
			this.cmbBlood.Size = new System.Drawing.Size(287, 24);
			this.cmbBlood.TabIndex = 51;
			// 
			// lblPhone
			// 
			this.lblPhone.AutoSize = true;
			this.lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPhone.Location = new System.Drawing.Point(326, 220);
			this.lblPhone.Name = "lblPhone";
			this.lblPhone.Size = new System.Drawing.Size(73, 20);
			this.lblPhone.TabIndex = 49;
			this.lblPhone.Text = "Phone :";
			// 
			// lblBlood
			// 
			this.lblBlood.AutoSize = true;
			this.lblBlood.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblBlood.Location = new System.Drawing.Point(258, 268);
			this.lblBlood.Name = "lblBlood";
			this.lblBlood.Size = new System.Drawing.Size(141, 20);
			this.lblBlood.TabIndex = 46;
			this.lblBlood.Text = "Blood GROUP :";
			// 
			// lblSearch
			// 
			this.lblSearch.AutoSize = true;
			this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblSearch.Location = new System.Drawing.Point(308, 406);
			this.lblSearch.Name = "lblSearch";
			this.lblSearch.Size = new System.Drawing.Size(86, 20);
			this.lblSearch.TabIndex = 45;
			this.lblSearch.Text = "Search  :";
			// 
			// lblDate
			// 
			this.lblDate.AutoSize = true;
			this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDate.Location = new System.Drawing.Point(223, 312);
			this.lblDate.Name = "lblDate";
			this.lblDate.Size = new System.Drawing.Size(171, 20);
			this.lblDate.TabIndex = 43;
			this.lblDate.Text = "Appointment Date :";
			this.lblDate.Click += new System.EventHandler(this.lblDate_Click);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(432, 404);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(287, 22);
			this.txtSearch.TabIndex = 40;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// txtPhone
			// 
			this.txtPhone.Location = new System.Drawing.Point(432, 218);
			this.txtPhone.Name = "txtPhone";
			this.txtPhone.Size = new System.Drawing.Size(287, 22);
			this.txtPhone.TabIndex = 39;
			// 
			// txtDonor
			// 
			this.txtDonor.Location = new System.Drawing.Point(432, 181);
			this.txtDonor.Name = "txtDonor";
			this.txtDonor.Size = new System.Drawing.Size(287, 22);
			this.txtDonor.TabIndex = 38;
			// 
			// lblDonor
			// 
			this.lblDonor.AutoSize = true;
			this.lblDonor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDonor.Location = new System.Drawing.Point(273, 183);
			this.lblDonor.Name = "lblDonor";
			this.lblDonor.Size = new System.Drawing.Size(126, 20);
			this.lblDonor.TabIndex = 36;
			this.lblDonor.Text = "Doner Name :";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.BackColor = System.Drawing.Color.Transparent;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.lblTitle.Location = new System.Drawing.Point(129, 37);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(932, 69);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "APPOINTMENT MANAGEMENT";
			this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// dtAppointment
			// 
			this.dtAppointment.Location = new System.Drawing.Point(432, 312);
			this.dtAppointment.Name = "dtAppointment";
			this.dtAppointment.Size = new System.Drawing.Size(287, 22);
			this.dtAppointment.TabIndex = 44;
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.DarkRed;
			this.panelTop.Controls.Add(this.lblTitle);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1182, 147);
			this.panelTop.TabIndex = 35;
			// 
			// cmbStatus
			// 
			this.cmbStatus.FormattingEnabled = true;
			this.cmbStatus.Location = new System.Drawing.Point(432, 361);
			this.cmbStatus.Name = "cmbStatus";
			this.cmbStatus.Size = new System.Drawing.Size(287, 24);
			this.cmbStatus.TabIndex = 78;
			this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
			// 
			// lblStatus
			// 
			this.lblStatus.AutoSize = true;
			this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblStatus.Location = new System.Drawing.Point(319, 361);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(75, 20);
			this.lblStatus.TabIndex = 77;
			this.lblStatus.Text = "Status :";
			// 
			// Appointment
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SaddleBrown;
			this.ClientSize = new System.Drawing.Size(1182, 853);
			this.Controls.Add(this.cmbStatus);
			this.Controls.Add(this.lblStatus);
			this.Controls.Add(this.dgvAppointment);
			this.Controls.Add(this.btnClear);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.cmbBlood);
			this.Controls.Add(this.lblPhone);
			this.Controls.Add(this.lblBlood);
			this.Controls.Add(this.lblSearch);
			this.Controls.Add(this.lblDate);
			this.Controls.Add(this.txtSearch);
			this.Controls.Add(this.txtPhone);
			this.Controls.Add(this.txtDonor);
			this.Controls.Add(this.lblDonor);
			this.Controls.Add(this.dtAppointment);
			this.Controls.Add(this.panelTop);
			this.Name = "Appointment";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Appointment";
			this.Load += new System.EventHandler(this.Appointment_Load);
			this.Click += new System.EventHandler(this.btnAdd_Click);
			((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).EndInit();
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvAppointment;
		private System.Windows.Forms.Button btnClear;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.ComboBox cmbBlood;
		private System.Windows.Forms.Label lblPhone;
		private System.Windows.Forms.Label lblBlood;
		private System.Windows.Forms.Label lblSearch;
		private System.Windows.Forms.Label lblDate;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.TextBox txtPhone;
		private System.Windows.Forms.TextBox txtDonor;
		private System.Windows.Forms.Label lblDonor;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.DateTimePicker dtAppointment;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.ComboBox cmbStatus;
		private System.Windows.Forms.Label lblStatus;
	}
}