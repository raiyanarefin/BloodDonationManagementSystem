namespace stuff_blood_donation_management_system_
{
	partial class Dashboard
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
			this.panelSidebar = new System.Windows.Forms.Panel();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.btnRequest = new System.Windows.Forms.Button();
			this.btnDonor = new System.Windows.Forms.Button();
			this.btnLogout = new System.Windows.Forms.Button();
			this.btnReports = new System.Windows.Forms.Button();
			this.btnDonation = new System.Windows.Forms.Button();
			this.btnAppointment = new System.Windows.Forms.Button();
			this.btnStock = new System.Windows.Forms.Button();
			this.btnDashboard = new System.Windows.Forms.Button();
			this.panelMain = new System.Windows.Forms.Panel();
			this.dgvRecentDonation = new System.Windows.Forms.DataGridView();
			this.panelAppointment = new System.Windows.Forms.Panel();
			this.lblTotalAppointment = new System.Windows.Forms.Label();
			this.lblAppointmentText = new System.Windows.Forms.Label();
			this.panelStaff = new System.Windows.Forms.Panel();
			this.lblStaffText = new System.Windows.Forms.Label();
			this.lblTotalStaff = new System.Windows.Forms.Label();
			this.panelDonation = new System.Windows.Forms.Panel();
			this.lblDonationText = new System.Windows.Forms.Label();
			this.lblTotalDonation = new System.Windows.Forms.Label();
			this.panelDonor = new System.Windows.Forms.Panel();
			this.lblDonorText = new System.Windows.Forms.Label();
			this.lblTotalDonor = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.panel3 = new System.Windows.Forms.Panel();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.lblWelcome = new System.Windows.Forms.Label();
			this.lblDashboard = new System.Windows.Forms.Label();
			this.btnNewLogout = new System.Windows.Forms.Button();
			this.panelSidebar.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.panelMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvRecentDonation)).BeginInit();
			this.panelAppointment.SuspendLayout();
			this.panelStaff.SuspendLayout();
			this.panelDonation.SuspendLayout();
			this.panelDonor.SuspendLayout();
			this.panel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			this.SuspendLayout();
			// 
			// panelSidebar
			// 
			this.panelSidebar.BackColor = System.Drawing.Color.DarkRed;
			this.panelSidebar.Controls.Add(this.btnNewLogout);
			this.panelSidebar.Controls.Add(this.pictureBox1);
			this.panelSidebar.Controls.Add(this.btnRequest);
			this.panelSidebar.Controls.Add(this.btnDonor);
			this.panelSidebar.Controls.Add(this.btnLogout);
			this.panelSidebar.Controls.Add(this.btnReports);
			this.panelSidebar.Controls.Add(this.btnDonation);
			this.panelSidebar.Controls.Add(this.btnAppointment);
			this.panelSidebar.Controls.Add(this.btnStock);
			this.panelSidebar.Controls.Add(this.btnDashboard);
			this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
			this.panelSidebar.Location = new System.Drawing.Point(0, 0);
			this.panelSidebar.Name = "panelSidebar";
			this.panelSidebar.Size = new System.Drawing.Size(220, 853);
			this.panelSidebar.TabIndex = 0;
			this.panelSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSidebar_Paint);
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox1.BackgroundImage = global::stuff_blood_donation_management_system_.Properties.Resources.ChatGPT_Image_May_15__2026__03_21_33_PM;
			this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
			this.pictureBox1.Location = new System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(220, 121);
			this.pictureBox1.TabIndex = 3;
			this.pictureBox1.TabStop = false;
			// 
			// btnRequest
			// 
			this.btnRequest.BackColor = System.Drawing.Color.Firebrick;
			this.btnRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRequest.ForeColor = System.Drawing.Color.White;
			this.btnRequest.Location = new System.Drawing.Point(12, 575);
			this.btnRequest.Name = "btnRequest";
			this.btnRequest.Size = new System.Drawing.Size(200, 50);
			this.btnRequest.TabIndex = 4;
			this.btnRequest.Text = "Blood Request";
			this.btnRequest.UseVisualStyleBackColor = false;
			this.btnRequest.Click += new System.EventHandler(this.btnBloodRequest_Click);
			// 
			// btnDonor
			// 
			this.btnDonor.BackColor = System.Drawing.Color.Firebrick;
			this.btnDonor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDonor.ForeColor = System.Drawing.Color.White;
			this.btnDonor.Location = new System.Drawing.Point(14, 230);
			this.btnDonor.Name = "btnDonor";
			this.btnDonor.Size = new System.Drawing.Size(200, 50);
			this.btnDonor.TabIndex = 2;
			this.btnDonor.Text = "Donor";
			this.btnDonor.UseVisualStyleBackColor = false;
			this.btnDonor.Click += new System.EventHandler(this.btnDonor_Click);
			// 
			// btnLogout
			// 
			this.btnLogout.BackColor = System.Drawing.Color.Firebrick;
			this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLogout.ForeColor = System.Drawing.Color.White;
			this.btnLogout.Location = new System.Drawing.Point(12, 920);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(200, 50);
			this.btnLogout.TabIndex = 7;
			this.btnLogout.Text = "Logout";
			this.btnLogout.UseVisualStyleBackColor = false;
			this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
			// 
			// btnReports
			// 
			this.btnReports.BackColor = System.Drawing.Color.Firebrick;
			this.btnReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnReports.ForeColor = System.Drawing.Color.White;
			this.btnReports.Location = new System.Drawing.Point(12, 656);
			this.btnReports.Name = "btnReports";
			this.btnReports.Size = new System.Drawing.Size(200, 50);
			this.btnReports.TabIndex = 5;
			this.btnReports.Text = "Reports";
			this.btnReports.UseVisualStyleBackColor = false;
			this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
			// 
			// btnDonation
			// 
			this.btnDonation.BackColor = System.Drawing.Color.Firebrick;
			this.btnDonation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDonation.ForeColor = System.Drawing.Color.White;
			this.btnDonation.Location = new System.Drawing.Point(14, 486);
			this.btnDonation.Name = "btnDonation";
			this.btnDonation.Size = new System.Drawing.Size(200, 50);
			this.btnDonation.TabIndex = 3;
			this.btnDonation.Text = "Donation";
			this.btnDonation.UseVisualStyleBackColor = false;
			this.btnDonation.Click += new System.EventHandler(this.btnDonation_Click);
			// 
			// btnAppointment
			// 
			this.btnAppointment.BackColor = System.Drawing.Color.Firebrick;
			this.btnAppointment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAppointment.ForeColor = System.Drawing.Color.White;
			this.btnAppointment.Location = new System.Drawing.Point(14, 402);
			this.btnAppointment.Name = "btnAppointment";
			this.btnAppointment.Size = new System.Drawing.Size(200, 50);
			this.btnAppointment.TabIndex = 2;
			this.btnAppointment.Text = "Appointment";
			this.btnAppointment.UseVisualStyleBackColor = false;
			this.btnAppointment.Click += new System.EventHandler(this.btnAppointment_Click);
			// 
			// btnStock
			// 
			this.btnStock.BackColor = System.Drawing.Color.Firebrick;
			this.btnStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnStock.ForeColor = System.Drawing.Color.White;
			this.btnStock.Location = new System.Drawing.Point(14, 311);
			this.btnStock.Name = "btnStock";
			this.btnStock.Size = new System.Drawing.Size(200, 50);
			this.btnStock.TabIndex = 1;
			this.btnStock.Text = "Blood Stock";
			this.btnStock.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
			this.btnStock.UseVisualStyleBackColor = false;
			this.btnStock.Click += new System.EventHandler(this.btnBloodStock_Click);
			// 
			// btnDashboard
			// 
			this.btnDashboard.BackColor = System.Drawing.Color.Firebrick;
			this.btnDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDashboard.ForeColor = System.Drawing.Color.White;
			this.btnDashboard.Location = new System.Drawing.Point(14, 151);
			this.btnDashboard.Name = "btnDashboard";
			this.btnDashboard.Size = new System.Drawing.Size(200, 50);
			this.btnDashboard.TabIndex = 0;
			this.btnDashboard.Text = "Dashboard";
			this.btnDashboard.UseVisualStyleBackColor = false;
			// 
			// panelMain
			// 
			this.panelMain.BackColor = System.Drawing.Color.SaddleBrown;
			this.panelMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.panelMain.Controls.Add(this.dgvRecentDonation);
			this.panelMain.Controls.Add(this.panelAppointment);
			this.panelMain.Controls.Add(this.panelStaff);
			this.panelMain.Controls.Add(this.panelDonation);
			this.panelMain.Controls.Add(this.panelDonor);
			this.panelMain.Controls.Add(this.label1);
			this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelMain.Location = new System.Drawing.Point(220, 0);
			this.panelMain.Name = "panelMain";
			this.panelMain.Size = new System.Drawing.Size(1121, 853);
			this.panelMain.TabIndex = 1;
			this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint);
			// 
			// dgvRecentDonation
			// 
			this.dgvRecentDonation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvRecentDonation.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders;
			this.dgvRecentDonation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvRecentDonation.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvRecentDonation.Location = new System.Drawing.Point(0, 575);
			this.dgvRecentDonation.Name = "dgvRecentDonation";
			this.dgvRecentDonation.ReadOnly = true;
			this.dgvRecentDonation.RowHeadersWidth = 51;
			this.dgvRecentDonation.RowTemplate.Height = 24;
			this.dgvRecentDonation.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvRecentDonation.Size = new System.Drawing.Size(1121, 278);
			this.dgvRecentDonation.TabIndex = 5;
			// 
			// panelAppointment
			// 
			this.panelAppointment.BackColor = System.Drawing.Color.SaddleBrown;
			this.panelAppointment.Controls.Add(this.lblTotalAppointment);
			this.panelAppointment.Controls.Add(this.lblAppointmentText);
			this.panelAppointment.Location = new System.Drawing.Point(44, 348);
			this.panelAppointment.Name = "panelAppointment";
			this.panelAppointment.Size = new System.Drawing.Size(220, 120);
			this.panelAppointment.TabIndex = 4;
			this.panelAppointment.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAppointment_Paint);
			// 
			// lblTotalAppointment
			// 
			this.lblTotalAppointment.AutoSize = true;
			this.lblTotalAppointment.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalAppointment.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblTotalAppointment.Location = new System.Drawing.Point(96, 75);
			this.lblTotalAppointment.Name = "lblTotalAppointment";
			this.lblTotalAppointment.Size = new System.Drawing.Size(27, 29);
			this.lblTotalAppointment.TabIndex = 4;
			this.lblTotalAppointment.Text = "0";
			// 
			// lblAppointmentText
			// 
			this.lblAppointmentText.AutoSize = true;
			this.lblAppointmentText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblAppointmentText.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblAppointmentText.Location = new System.Drawing.Point(41, 24);
			this.lblAppointmentText.Name = "lblAppointmentText";
			this.lblAppointmentText.Size = new System.Drawing.Size(133, 25);
			this.lblAppointmentText.TabIndex = 3;
			this.lblAppointmentText.Text = "Appointment";
			this.lblAppointmentText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// panelStaff
			// 
			this.panelStaff.BackColor = System.Drawing.Color.SaddleBrown;
			this.panelStaff.Controls.Add(this.lblStaffText);
			this.panelStaff.Controls.Add(this.lblTotalStaff);
			this.panelStaff.Location = new System.Drawing.Point(665, 348);
			this.panelStaff.Name = "panelStaff";
			this.panelStaff.Size = new System.Drawing.Size(220, 120);
			this.panelStaff.TabIndex = 4;
			// 
			// lblStaffText
			// 
			this.lblStaffText.AutoSize = true;
			this.lblStaffText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblStaffText.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblStaffText.Location = new System.Drawing.Point(70, 33);
			this.lblStaffText.Name = "lblStaffText";
			this.lblStaffText.Size = new System.Drawing.Size(57, 25);
			this.lblStaffText.TabIndex = 2;
			this.lblStaffText.Text = "Stuff";
			this.lblStaffText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTotalStaff
			// 
			this.lblTotalStaff.AutoSize = true;
			this.lblTotalStaff.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalStaff.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.lblTotalStaff.Location = new System.Drawing.Point(84, 75);
			this.lblTotalStaff.Name = "lblTotalStaff";
			this.lblTotalStaff.Size = new System.Drawing.Size(27, 29);
			this.lblTotalStaff.TabIndex = 3;
			this.lblTotalStaff.Text = "0";
			// 
			// panelDonation
			// 
			this.panelDonation.BackColor = System.Drawing.Color.SaddleBrown;
			this.panelDonation.Controls.Add(this.lblDonationText);
			this.panelDonation.Controls.Add(this.lblTotalDonation);
			this.panelDonation.Location = new System.Drawing.Point(665, 167);
			this.panelDonation.Name = "panelDonation";
			this.panelDonation.Size = new System.Drawing.Size(220, 120);
			this.panelDonation.TabIndex = 4;
			// 
			// lblDonationText
			// 
			this.lblDonationText.AutoSize = true;
			this.lblDonationText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDonationText.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblDonationText.Location = new System.Drawing.Point(39, 30);
			this.lblDonationText.Name = "lblDonationText";
			this.lblDonationText.Size = new System.Drawing.Size(153, 25);
			this.lblDonationText.TabIndex = 1;
			this.lblDonationText.Text = "Total Donation";
			this.lblDonationText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTotalDonation
			// 
			this.lblTotalDonation.AutoSize = true;
			this.lblTotalDonation.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalDonation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.lblTotalDonation.Location = new System.Drawing.Point(83, 69);
			this.lblTotalDonation.Name = "lblTotalDonation";
			this.lblTotalDonation.Size = new System.Drawing.Size(31, 32);
			this.lblTotalDonation.TabIndex = 2;
			this.lblTotalDonation.Text = "0";
			// 
			// panelDonor
			// 
			this.panelDonor.BackColor = System.Drawing.Color.SaddleBrown;
			this.panelDonor.Controls.Add(this.lblDonorText);
			this.panelDonor.Controls.Add(this.lblTotalDonor);
			this.panelDonor.Location = new System.Drawing.Point(44, 167);
			this.panelDonor.Name = "panelDonor";
			this.panelDonor.Size = new System.Drawing.Size(220, 120);
			this.panelDonor.TabIndex = 3;
			// 
			// lblDonorText
			// 
			this.lblDonorText.AutoSize = true;
			this.lblDonorText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDonorText.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblDonorText.Location = new System.Drawing.Point(49, 30);
			this.lblDonorText.Name = "lblDonorText";
			this.lblDonorText.Size = new System.Drawing.Size(125, 25);
			this.lblDonorText.TabIndex = 1;
			this.lblDonorText.Text = "Total Doner";
			this.lblDonorText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTotalDonor
			// 
			this.lblTotalDonor.AutoSize = true;
			this.lblTotalDonor.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalDonor.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblTotalDonor.Location = new System.Drawing.Point(93, 69);
			this.lblTotalDonor.Name = "lblTotalDonor";
			this.lblTotalDonor.Size = new System.Drawing.Size(31, 32);
			this.lblTotalDonor.TabIndex = 0;
			this.lblTotalDonor.Text = "0";
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(44, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "label1";
			// 
			// panel3
			// 
			this.panel3.BackColor = System.Drawing.Color.DarkRed;
			this.panel3.Controls.Add(this.pictureBox2);
			this.panel3.Controls.Add(this.lblWelcome);
			this.panel3.Controls.Add(this.lblDashboard);
			this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new System.Drawing.Point(220, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(1121, 121);
			this.panel3.TabIndex = 1;
			// 
			// pictureBox2
			// 
			this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox2.BackgroundImage = global::stuff_blood_donation_management_system_.Properties.Resources.ChatGPT_Image_May_18__2026__12_09_48_AM;
			this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Right;
			this.pictureBox2.Location = new System.Drawing.Point(985, 0);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(136, 121);
			this.pictureBox2.TabIndex = 8;
			this.pictureBox2.TabStop = false;
			// 
			// lblWelcome
			// 
			this.lblWelcome.AutoSize = true;
			this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
			this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblWelcome.ForeColor = System.Drawing.Color.White;
			this.lblWelcome.Location = new System.Drawing.Point(531, 43);
			this.lblWelcome.Name = "lblWelcome";
			this.lblWelcome.Size = new System.Drawing.Size(170, 38);
			this.lblWelcome.TabIndex = 2;
			this.lblWelcome.Text = "Welcome ";
			// 
			// lblDashboard
			// 
			this.lblDashboard.AutoSize = true;
			this.lblDashboard.BackColor = System.Drawing.Color.Transparent;
			this.lblDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDashboard.ForeColor = System.Drawing.Color.White;
			this.lblDashboard.Location = new System.Drawing.Point(71, 43);
			this.lblDashboard.Name = "lblDashboard";
			this.lblDashboard.Size = new System.Drawing.Size(186, 38);
			this.lblDashboard.TabIndex = 1;
			this.lblDashboard.Text = "Dashboard";
			// 
			// btnNewLogout
			// 
			this.btnNewLogout.BackColor = System.Drawing.Color.Firebrick;
			this.btnNewLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnNewLogout.ForeColor = System.Drawing.Color.White;
			this.btnNewLogout.Location = new System.Drawing.Point(14, 781);
			this.btnNewLogout.Name = "btnNewLogout";
			this.btnNewLogout.Size = new System.Drawing.Size(200, 50);
			this.btnNewLogout.TabIndex = 6;
			this.btnNewLogout.Text = "Logout";
			this.btnNewLogout.UseVisualStyleBackColor = false;
			
			// 
			// Dashboard
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(1341, 853);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.panelMain);
			this.Controls.Add(this.panelSidebar);
			this.Name = "Dashboard";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Dashboard";
			this.panelSidebar.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.panelMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvRecentDonation)).EndInit();
			this.panelAppointment.ResumeLayout(false);
			this.panelAppointment.PerformLayout();
			this.panelStaff.ResumeLayout(false);
			this.panelStaff.PerformLayout();
			this.panelDonation.ResumeLayout(false);
			this.panelDonation.PerformLayout();
			this.panelDonor.ResumeLayout(false);
			this.panelDonor.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panelSidebar;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Panel panelMain;
		private System.Windows.Forms.Button btnDashboard;
		private System.Windows.Forms.Button btnRequest;
		private System.Windows.Forms.Button btnDonor;
		private System.Windows.Forms.Button btnLogout;
		private System.Windows.Forms.Button btnReports;
		private System.Windows.Forms.Button btnDonation;
		private System.Windows.Forms.Button btnAppointment;
		private System.Windows.Forms.Button btnStock;
		private System.Windows.Forms.Label lblDashboard;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lblWelcome;
		private System.Windows.Forms.Panel panelDonor;
		private System.Windows.Forms.Panel panelAppointment;
		private System.Windows.Forms.Label lblTotalAppointment;
		private System.Windows.Forms.Label lblAppointmentText;
		private System.Windows.Forms.Panel panelStaff;
		private System.Windows.Forms.Label lblStaffText;
		private System.Windows.Forms.Label lblTotalStaff;
		private System.Windows.Forms.Panel panelDonation;
		private System.Windows.Forms.Label lblDonationText;
		private System.Windows.Forms.Label lblTotalDonation;
		private System.Windows.Forms.Label lblDonorText;
		private System.Windows.Forms.Label lblTotalDonor;
		private System.Windows.Forms.DataGridView dgvRecentDonation;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.Button btnNewLogout;
	}
}