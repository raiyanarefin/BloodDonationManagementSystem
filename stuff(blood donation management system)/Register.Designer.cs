namespace stuff_blood_donation_management_system_
{
	partial class Register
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
			this.lblTitle = new System.Windows.Forms.Label();
			this.txtName = new System.Windows.Forms.TextBox();
			this.txtUsername = new System.Windows.Forms.TextBox();
			this.txtPassword = new System.Windows.Forms.TextBox();
			this.txtPhone = new System.Windows.Forms.TextBox();
			this.lblName = new System.Windows.Forms.Label();
			this.panelTop = new System.Windows.Forms.Panel();
			this.lblPassword = new System.Windows.Forms.Label();
			this.lblUsername = new System.Windows.Forms.Label();
			this.lblPhone = new System.Windows.Forms.Label();
			this.lblRole = new System.Windows.Forms.Label();
			this.cmbRole = new System.Windows.Forms.ComboBox();
			this.btnRegister = new System.Windows.Forms.Button();
			this.btnBack = new System.Windows.Forms.Button();
			this.panelTop.SuspendLayout();
			this.SuspendLayout();
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblTitle.Location = new System.Drawing.Point(202, 9);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(691, 69);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "REGISTRATION FORM";
			// 
			// txtName
			// 
			this.txtName.Location = new System.Drawing.Point(429, 134);
			this.txtName.Name = "txtName";
			this.txtName.Size = new System.Drawing.Size(199, 22);
			this.txtName.TabIndex = 1;
			// 
			// txtUsername
			// 
			this.txtUsername.Location = new System.Drawing.Point(429, 190);
			this.txtUsername.Name = "txtUsername";
			this.txtUsername.Size = new System.Drawing.Size(199, 22);
			this.txtUsername.TabIndex = 2;
			// 
			// txtPassword
			// 
			this.txtPassword.Location = new System.Drawing.Point(429, 238);
			this.txtPassword.Name = "txtPassword";
			this.txtPassword.Size = new System.Drawing.Size(199, 22);
			this.txtPassword.TabIndex = 3;
			// 
			// txtPhone
			// 
			this.txtPhone.Location = new System.Drawing.Point(429, 302);
			this.txtPhone.Name = "txtPhone";
			this.txtPhone.Size = new System.Drawing.Size(199, 22);
			this.txtPhone.TabIndex = 4;
			// 
			// lblName
			// 
			this.lblName.AutoSize = true;
			this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblName.Location = new System.Drawing.Point(300, 134);
			this.lblName.Name = "lblName";
			this.lblName.Size = new System.Drawing.Size(81, 25);
			this.lblName.TabIndex = 6;
			this.lblName.Text = "Name :";
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.DarkRed;
			this.panelTop.Controls.Add(this.lblTitle);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1095, 100);
			this.panelTop.TabIndex = 10;
			// 
			// lblPassword
			// 
			this.lblPassword.AutoSize = true;
			this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPassword.Location = new System.Drawing.Point(266, 235);
			this.lblPassword.Name = "lblPassword";
			this.lblPassword.Size = new System.Drawing.Size(119, 25);
			this.lblPassword.TabIndex = 11;
			this.lblPassword.Text = "Password :";
			// 
			// lblUsername
			// 
			this.lblUsername.AutoSize = true;
			this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblUsername.Location = new System.Drawing.Point(262, 186);
			this.lblUsername.Name = "lblUsername";
			this.lblUsername.Size = new System.Drawing.Size(123, 25);
			this.lblUsername.TabIndex = 12;
			this.lblUsername.Text = "Username :";
			// 
			// lblPhone
			// 
			this.lblPhone.AutoSize = true;
			this.lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPhone.Location = new System.Drawing.Point(300, 299);
			this.lblPhone.Name = "lblPhone";
			this.lblPhone.Size = new System.Drawing.Size(87, 25);
			this.lblPhone.TabIndex = 13;
			this.lblPhone.Text = "Phone :";
			// 
			// lblRole
			// 
			this.lblRole.AutoSize = true;
			this.lblRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblRole.Location = new System.Drawing.Point(317, 366);
			this.lblRole.Name = "lblRole";
			this.lblRole.Size = new System.Drawing.Size(68, 25);
			this.lblRole.TabIndex = 14;
			this.lblRole.Text = "Role :";
			// 
			// cmbRole
			// 
			this.cmbRole.FormattingEnabled = true;
			this.cmbRole.Items.AddRange(new object[] {
            "Admin",
            "Staff",
            "Manager"});
			this.cmbRole.Location = new System.Drawing.Point(429, 366);
			this.cmbRole.Name = "cmbRole";
			this.cmbRole.Size = new System.Drawing.Size(199, 24);
			this.cmbRole.TabIndex = 15;
			// 
			// btnRegister
			// 
			this.btnRegister.AutoSize = true;
			this.btnRegister.BackColor = System.Drawing.Color.Firebrick;
			this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRegister.ForeColor = System.Drawing.Color.White;
			this.btnRegister.Location = new System.Drawing.Point(204, 464);
			this.btnRegister.Name = "btnRegister";
			this.btnRegister.Size = new System.Drawing.Size(193, 37);
			this.btnRegister.TabIndex = 28;
			this.btnRegister.Text = "Register";
			this.btnRegister.UseVisualStyleBackColor = false;
			this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
			// 
			// btnBack
			// 
			this.btnBack.AutoSize = true;
			this.btnBack.BackColor = System.Drawing.Color.Firebrick;
			this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBack.ForeColor = System.Drawing.Color.White;
			this.btnBack.Location = new System.Drawing.Point(622, 473);
			this.btnBack.Name = "btnBack";
			this.btnBack.Size = new System.Drawing.Size(193, 37);
			this.btnBack.TabIndex = 29;
			this.btnBack.Text = "BACK TO LOGIN";
			this.btnBack.UseVisualStyleBackColor = false;
			this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
			// 
			// Register
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SaddleBrown;
			this.ClientSize = new System.Drawing.Size(1095, 538);
			this.Controls.Add(this.btnBack);
			this.Controls.Add(this.btnRegister);
			this.Controls.Add(this.cmbRole);
			this.Controls.Add(this.lblRole);
			this.Controls.Add(this.lblPhone);
			this.Controls.Add(this.lblUsername);
			this.Controls.Add(this.lblPassword);
			this.Controls.Add(this.panelTop);
			this.Controls.Add(this.lblName);
			this.Controls.Add(this.txtPhone);
			this.Controls.Add(this.txtPassword);
			this.Controls.Add(this.txtUsername);
			this.Controls.Add(this.txtName);
			this.Name = "Register";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "REGISTATION";
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.TextBox txtName;
		private System.Windows.Forms.TextBox txtUsername;
		private System.Windows.Forms.TextBox txtPassword;
		private System.Windows.Forms.TextBox txtPhone;
		private System.Windows.Forms.Label lblName;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.Label lblPassword;
		private System.Windows.Forms.Label lblUsername;
		private System.Windows.Forms.Label lblPhone;
		private System.Windows.Forms.Label lblRole;
		private System.Windows.Forms.ComboBox cmbRole;
		private System.Windows.Forms.Button btnRegister;
		private System.Windows.Forms.Button btnBack;
	}
}