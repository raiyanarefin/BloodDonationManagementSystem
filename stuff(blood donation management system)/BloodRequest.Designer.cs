namespace stuff_blood_donation_management_system_
{
	partial class BloodRequest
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
			this.dgvRequest = new System.Windows.Forms.DataGridView();
			this.btnClear = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.lblTitle = new System.Windows.Forms.Label();
			this.panelTop = new System.Windows.Forms.Panel();
			this.cmbBlood = new System.Windows.Forms.ComboBox();
			this.rtxtAddress = new System.Windows.Forms.RichTextBox();
			this.lblAddress = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.dtDOB = new System.Windows.Forms.DateTimePicker();
			this.lblDOB = new System.Windows.Forms.Label();
			this.cmbGender = new System.Windows.Forms.ComboBox();
			this.txtSearchPatient = new System.Windows.Forms.TextBox();
			this.txtPatientName = new System.Windows.Forms.TextBox();
			this.lblGender = new System.Windows.Forms.Label();
			this.lblName = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvRequest)).BeginInit();
			this.panelTop.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvRequest
			// 
			this.dgvRequest.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvRequest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvRequest.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvRequest.Location = new System.Drawing.Point(0, 613);
			this.dgvRequest.Name = "dgvRequest";
			this.dgvRequest.ReadOnly = true;
			this.dgvRequest.RowHeadersWidth = 51;
			this.dgvRequest.RowTemplate.Height = 24;
			this.dgvRequest.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvRequest.Size = new System.Drawing.Size(1182, 240);
			this.dgvRequest.TabIndex = 72;
			this.dgvRequest.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequest_CellClick);
			// 
			// btnClear
			// 
			this.btnClear.AutoSize = true;
			this.btnClear.BackColor = System.Drawing.Color.Firebrick;
			this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClear.ForeColor = System.Drawing.Color.White;
			this.btnClear.Location = new System.Drawing.Point(800, 509);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(93, 37);
			this.btnClear.TabIndex = 71;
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
			this.btnDelete.Location = new System.Drawing.Point(522, 500);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(93, 37);
			this.btnDelete.TabIndex = 70;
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
			this.btnUpdate.Location = new System.Drawing.Point(201, 500);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(93, 37);
			this.btnUpdate.TabIndex = 69;
			this.btnUpdate.Text = "Update";
			this.btnUpdate.UseVisualStyleBackColor = false;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.BackColor = System.Drawing.Color.Transparent;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.lblTitle.Location = new System.Drawing.Point(98, 37);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(1016, 69);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "BLOOD REQUEST MANAGEMENT";
			this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.DarkRed;
			this.panelTop.Controls.Add(this.lblTitle);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1182, 147);
			this.panelTop.TabIndex = 57;
			// 
			// cmbBlood
			// 
			this.cmbBlood.FormattingEnabled = true;
			this.cmbBlood.Location = new System.Drawing.Point(444, 282);
			this.cmbBlood.Name = "cmbBlood";
			this.cmbBlood.Size = new System.Drawing.Size(287, 24);
			this.cmbBlood.TabIndex = 88;
			// 
			// rtxtAddress
			// 
			this.rtxtAddress.Location = new System.Drawing.Point(444, 364);
			this.rtxtAddress.Name = "rtxtAddress";
			this.rtxtAddress.Size = new System.Drawing.Size(287, 71);
			this.rtxtAddress.TabIndex = 87;
			this.rtxtAddress.Text = "";
			// 
			// lblAddress
			// 
			this.lblAddress.AutoSize = true;
			this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblAddress.Location = new System.Drawing.Point(309, 385);
			this.lblAddress.Name = "lblAddress";
			this.lblAddress.Size = new System.Drawing.Size(90, 20);
			this.lblAddress.TabIndex = 86;
			this.lblAddress.Text = "Address :";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(267, 282);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(141, 20);
			this.label1.TabIndex = 85;
			this.label1.Text = "Blood GROUP :";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(265, 323);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(149, 20);
			this.label2.TabIndex = 84;
			this.label2.Text = "Search patient  :";
			// 
			// dtDOB
			// 
			this.dtDOB.Location = new System.Drawing.Point(441, 237);
			this.dtDOB.Name = "dtDOB";
			this.dtDOB.Size = new System.Drawing.Size(287, 22);
			this.dtDOB.TabIndex = 83;
			// 
			// lblDOB
			// 
			this.lblDOB.AutoSize = true;
			this.lblDOB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDOB.Location = new System.Drawing.Point(268, 237);
			this.lblDOB.Name = "lblDOB";
			this.lblDOB.Size = new System.Drawing.Size(140, 20);
			this.lblDOB.TabIndex = 82;
			this.lblDOB.Text = "Death of Birth :";
			// 
			// cmbGender
			// 
			this.cmbGender.FormattingEnabled = true;
			this.cmbGender.Location = new System.Drawing.Point(441, 198);
			this.cmbGender.Name = "cmbGender";
			this.cmbGender.Size = new System.Drawing.Size(287, 24);
			this.cmbGender.TabIndex = 81;
			
			// 
			// txtSearchPatient
			// 
			this.txtSearchPatient.Location = new System.Drawing.Point(444, 323);
			this.txtSearchPatient.Name = "txtSearchPatient";
			this.txtSearchPatient.Size = new System.Drawing.Size(287, 22);
			this.txtSearchPatient.TabIndex = 80;
			// 
			// txtPatientName
			// 
			this.txtPatientName.Location = new System.Drawing.Point(441, 164);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.Size = new System.Drawing.Size(287, 22);
			this.txtPatientName.TabIndex = 79;
			// 
			// lblGender
			// 
			this.lblGender.AutoSize = true;
			this.lblGender.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblGender.Location = new System.Drawing.Point(326, 202);
			this.lblGender.Name = "lblGender";
			this.lblGender.Size = new System.Drawing.Size(82, 20);
			this.lblGender.TabIndex = 78;
			this.lblGender.Text = "Gender :";
			// 
			// lblName
			// 
			this.lblName.AutoSize = true;
			this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblName.Location = new System.Drawing.Point(282, 166);
			this.lblName.Name = "lblName";
			this.lblName.Size = new System.Drawing.Size(134, 20);
			this.lblName.TabIndex = 77;
			this.lblName.Text = "Patient Name :";
			// 
			// BloodRequest
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SaddleBrown;
			this.ClientSize = new System.Drawing.Size(1182, 853);
			this.Controls.Add(this.cmbBlood);
			this.Controls.Add(this.rtxtAddress);
			this.Controls.Add(this.lblAddress);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.dtDOB);
			this.Controls.Add(this.lblDOB);
			this.Controls.Add(this.cmbGender);
			this.Controls.Add(this.txtSearchPatient);
			this.Controls.Add(this.txtPatientName);
			this.Controls.Add(this.lblGender);
			this.Controls.Add(this.lblName);
			this.Controls.Add(this.dgvRequest);
			this.Controls.Add(this.btnClear);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.panelTop);
			this.Name = "BloodRequest";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BloodRequest";
			((System.ComponentModel.ISupportInitialize)(this.dgvRequest)).EndInit();
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvRequest;
		private System.Windows.Forms.Button btnClear;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.ComboBox cmbBlood;
		private System.Windows.Forms.RichTextBox rtxtAddress;
		private System.Windows.Forms.Label lblAddress;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.DateTimePicker dtDOB;
		private System.Windows.Forms.Label lblDOB;
		private System.Windows.Forms.ComboBox cmbGender;
		private System.Windows.Forms.TextBox txtSearchPatient;
		private System.Windows.Forms.TextBox txtPatientName;
		private System.Windows.Forms.Label lblGender;
		private System.Windows.Forms.Label lblName;
	}
}