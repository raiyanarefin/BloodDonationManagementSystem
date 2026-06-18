namespace stuff_blood_donation_management_system_
{
	partial class BloodStock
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
			this.lblQuantity = new System.Windows.Forms.Label();
			this.panelTop = new System.Windows.Forms.Panel();
			this.lblBlood = new System.Windows.Forms.Label();
			this.lblDate = new System.Windows.Forms.Label();
			this.lblSearch = new System.Windows.Forms.Label();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.dtUpdate = new System.Windows.Forms.DateTimePicker();
			this.cmbBlood = new System.Windows.Forms.ComboBox();
			this.dgvStock = new System.Windows.Forms.DataGridView();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnClear = new System.Windows.Forms.Button();
			this.panelTop.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
			this.SuspendLayout();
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
			this.lblTitle.Size = new System.Drawing.Size(474, 69);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "BLOOD STOCK";
			// 
			// lblQuantity
			// 
			this.lblQuantity.AutoSize = true;
			this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblQuantity.Location = new System.Drawing.Point(240, 259);
			this.lblQuantity.Name = "lblQuantity";
			this.lblQuantity.Size = new System.Drawing.Size(106, 25);
			this.lblQuantity.TabIndex = 1;
			this.lblQuantity.Text = "Quantity :";
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.DarkRed;
			this.panelTop.Controls.Add(this.lblTitle);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1182, 148);
			this.panelTop.TabIndex = 0;
			// 
			// lblBlood
			// 
			this.lblBlood.AutoSize = true;
			this.lblBlood.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblBlood.Location = new System.Drawing.Point(201, 209);
			this.lblBlood.Name = "lblBlood";
			this.lblBlood.Size = new System.Drawing.Size(145, 25);
			this.lblBlood.TabIndex = 2;
			this.lblBlood.Text = "Blood Group :";
			// 
			// lblDate
			// 
			this.lblDate.AutoSize = true;
			this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDate.Location = new System.Drawing.Point(193, 302);
			this.lblDate.Name = "lblDate";
			this.lblDate.Size = new System.Drawing.Size(153, 25);
			this.lblDate.TabIndex = 3;
			this.lblDate.Text = "Last Updated :";
			// 
			// lblSearch
			// 
			this.lblSearch.AutoSize = true;
			this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblSearch.Location = new System.Drawing.Point(193, 347);
			this.lblSearch.Name = "lblSearch";
			this.lblSearch.Size = new System.Drawing.Size(155, 25);
			this.lblSearch.TabIndex = 4;
			this.lblSearch.Text = "Search Blood :";
			// 
			// txtQuantity
			// 
			this.txtQuantity.Location = new System.Drawing.Point(372, 259);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(228, 22);
			this.txtQuantity.TabIndex = 5;
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(372, 351);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(228, 22);
			this.txtSearch.TabIndex = 6;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// dtUpdate
			// 
			this.dtUpdate.Location = new System.Drawing.Point(372, 302);
			this.dtUpdate.Name = "dtUpdate";
			this.dtUpdate.Size = new System.Drawing.Size(228, 22);
			this.dtUpdate.TabIndex = 8;
			// 
			// cmbBlood
			// 
			this.cmbBlood.FormattingEnabled = true;
			this.cmbBlood.Location = new System.Drawing.Point(372, 209);
			this.cmbBlood.Name = "cmbBlood";
			this.cmbBlood.Size = new System.Drawing.Size(228, 24);
			this.cmbBlood.TabIndex = 9;
			// 
			// dgvStock
			// 
			this.dgvStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvStock.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvStock.Location = new System.Drawing.Point(0, 656);
			this.dgvStock.Name = "dgvStock";
			this.dgvStock.RowHeadersWidth = 51;
			this.dgvStock.RowTemplate.Height = 24;
			this.dgvStock.Size = new System.Drawing.Size(1182, 197);
			this.dgvStock.TabIndex = 10;
			this.dgvStock.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStock_CellClick);
			// 
			// btnAdd
			// 
			this.btnAdd.AutoSize = true;
			this.btnAdd.BackColor = System.Drawing.Color.Firebrick;
			this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAdd.ForeColor = System.Drawing.Color.White;
			this.btnAdd.Location = new System.Drawing.Point(82, 421);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(93, 37);
			this.btnAdd.TabIndex = 28;
			this.btnAdd.Text = "Add";
			this.btnAdd.UseVisualStyleBackColor = false;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.AutoSize = true;
			this.btnUpdate.BackColor = System.Drawing.Color.Firebrick;
			this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnUpdate.ForeColor = System.Drawing.Color.White;
			this.btnUpdate.Location = new System.Drawing.Point(409, 421);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(93, 37);
			this.btnUpdate.TabIndex = 29;
			this.btnUpdate.Text = "Update";
			this.btnUpdate.UseVisualStyleBackColor = false;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.AutoSize = true;
			this.btnDelete.BackColor = System.Drawing.Color.Firebrick;
			this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDelete.ForeColor = System.Drawing.Color.White;
			this.btnDelete.Location = new System.Drawing.Point(741, 421);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(93, 37);
			this.btnDelete.TabIndex = 33;
			this.btnDelete.Text = "Delete";
			this.btnDelete.UseVisualStyleBackColor = false;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnClear
			// 
			this.btnClear.AutoSize = true;
			this.btnClear.BackColor = System.Drawing.Color.Firebrick;
			this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClear.ForeColor = System.Drawing.Color.White;
			this.btnClear.Location = new System.Drawing.Point(1037, 421);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(93, 37);
			this.btnClear.TabIndex = 34;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = false;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
			// 
			// BloodStock
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SaddleBrown;
			this.ClientSize = new System.Drawing.Size(1182, 853);
			this.Controls.Add(this.btnClear);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.dgvStock);
			this.Controls.Add(this.cmbBlood);
			this.Controls.Add(this.dtUpdate);
			this.Controls.Add(this.txtSearch);
			this.Controls.Add(this.txtQuantity);
			this.Controls.Add(this.lblSearch);
			this.Controls.Add(this.lblDate);
			this.Controls.Add(this.lblBlood);
			this.Controls.Add(this.panelTop);
			this.Controls.Add(this.lblQuantity);
			this.Name = "BloodStock";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BloodStock";
			this.Load += new System.EventHandler(this.BloodStock_Load);
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Label lblQuantity;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.Label lblBlood;
		private System.Windows.Forms.Label lblDate;
		private System.Windows.Forms.Label lblSearch;
		private System.Windows.Forms.TextBox txtQuantity;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.DateTimePicker dtUpdate;
		private System.Windows.Forms.ComboBox cmbBlood;
		private System.Windows.Forms.DataGridView dgvStock;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnClear;
	}
}