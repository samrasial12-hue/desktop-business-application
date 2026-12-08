namespace AgriculturalManagementSystem.forms
{
    partial class AdminDashboard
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
            lblHeading = new Label();
            btnAddCrop = new Button();
            btnViewCrops = new Button();
            btnUpdateCrop = new Button();
            btnDeleteCrop = new Button();
            btnSearchCrop = new Button();
            btnViewHistory = new Button();
            dgvCrops = new DataGridView();
            colCropName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvCrops).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(265, 123);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(379, 48);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "ADMIN DASHBOARD";
            lblHeading.Click += lblHeading_Click;
            // 
            // btnAddCrop
            // 
            btnAddCrop.Location = new Point(73, 27);
            btnAddCrop.Name = "btnAddCrop";
            btnAddCrop.Size = new Size(112, 34);
            btnAddCrop.TabIndex = 1;
            btnAddCrop.Text = "Add Crop";
            btnAddCrop.UseVisualStyleBackColor = true;
            btnAddCrop.Click += btnAddCrop_Click;
            // 
            // btnViewCrops
            // 
            btnViewCrops.Location = new Point(73, 85);
            btnViewCrops.Name = "btnViewCrops";
            btnViewCrops.Size = new Size(112, 34);
            btnViewCrops.TabIndex = 2;
            btnViewCrops.Text = "View Crops";
            btnViewCrops.UseVisualStyleBackColor = true;
            btnViewCrops.Click += button2_Click;
            // 
            // btnUpdateCrop
            // 
            btnUpdateCrop.Location = new Point(73, 147);
            btnUpdateCrop.Name = "btnUpdateCrop";
            btnUpdateCrop.Size = new Size(112, 34);
            btnUpdateCrop.TabIndex = 3;
            btnUpdateCrop.Text = "Update Crop";
            btnUpdateCrop.UseVisualStyleBackColor = true;
            btnUpdateCrop.Click += btnUpdateCrop_Click;
            // 
            // btnDeleteCrop
            // 
            btnDeleteCrop.Location = new Point(73, 210);
            btnDeleteCrop.Name = "btnDeleteCrop";
            btnDeleteCrop.Size = new Size(112, 34);
            btnDeleteCrop.TabIndex = 4;
            btnDeleteCrop.Text = "Delete Crop";
            btnDeleteCrop.UseVisualStyleBackColor = true;
            btnDeleteCrop.Click += btnDeleteCrop_Click;
            // 
            // btnSearchCrop
            // 
            btnSearchCrop.Location = new Point(73, 272);
            btnSearchCrop.Name = "btnSearchCrop";
            btnSearchCrop.Size = new Size(112, 34);
            btnSearchCrop.TabIndex = 5;
            btnSearchCrop.Text = "Search Crop";
            btnSearchCrop.UseVisualStyleBackColor = true;
            btnSearchCrop.Click += btnSearchCrop_Click;
            // 
            // btnViewHistory
            // 
            btnViewHistory.Location = new Point(73, 343);
            btnViewHistory.Name = "btnViewHistory";
            btnViewHistory.Size = new Size(112, 34);
            btnViewHistory.TabIndex = 6;
            btnViewHistory.Text = "View History";
            btnViewHistory.UseVisualStyleBackColor = true;
            btnViewHistory.Click += btnViewHistory_Click;
            // 
            // dgvCrops
            // 
            dgvCrops.AllowUserToAddRows = false;
            dgvCrops.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCrops.Columns.AddRange(new DataGridViewColumn[] { colCropName, colQuantity, colPrice });
            dgvCrops.Location = new Point(587, 198);
            dgvCrops.MultiSelect = false;
            dgvCrops.Name = "dgvCrops";
            dgvCrops.ReadOnly = true;
            dgvCrops.RowHeadersVisible = false;
            dgvCrops.RowHeadersWidth = 62;
            dgvCrops.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCrops.Size = new Size(360, 225);
            dgvCrops.TabIndex = 7;
            dgvCrops.CellContentClick += dgvCrops_CellContentClick;
            // 
            // colCropName
            // 
            colCropName.HeaderText = "Crop Name";
            colCropName.MinimumWidth = 8;
            colCropName.Name = "colCropName";
            colCropName.ReadOnly = true;
            colCropName.Width = 150;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Quantity (kg)";
            colQuantity.MinimumWidth = 8;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 150;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 8;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 150;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 544);
            Controls.Add(dgvCrops);
            Controls.Add(btnViewHistory);
            Controls.Add(btnSearchCrop);
            Controls.Add(btnDeleteCrop);
            Controls.Add(btnUpdateCrop);
            Controls.Add(btnViewCrops);
            Controls.Add(btnAddCrop);
            Controls.Add(lblHeading);
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard - Agricultural Management System";
            ((System.ComponentModel.ISupportInitialize)dgvCrops).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Button btnAddCrop;
        private Button btnViewCrops;
        private Button btnUpdateCrop;
        private Button btnDeleteCrop;
        private Button btnSearchCrop;
        private Button btnViewHistory;
        private DataGridView dgvCrops;
        private DataGridViewTextBoxColumn colCropName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colPrice;
        private void dgvCrops_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}