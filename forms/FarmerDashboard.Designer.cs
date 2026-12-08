namespace AgriculturalManagementSystem.forms
{
    partial class FarmerDashboard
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
            btnViewCrops = new Button();
            btnSearchCrop = new Button();
            btnBuyCrop = new Button();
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
            lblHeading.Location = new Point(226, 28);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(397, 48);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "FARMER DASHBOARD";
            lblHeading.Click += lblHeading_Click;
            // 
            // btnViewCrops
            // 
            btnViewCrops.Location = new Point(81, 99);
            btnViewCrops.Name = "btnViewCrops";
            btnViewCrops.Size = new Size(112, 34);
            btnViewCrops.TabIndex = 1;
            btnViewCrops.Text = "View Crops";
            btnViewCrops.UseVisualStyleBackColor = true;
            btnViewCrops.Click += btnViewCrops_Click;
            // 
            // btnSearchCrop
            // 
            btnSearchCrop.Location = new Point(81, 177);
            btnSearchCrop.Name = "btnSearchCrop";
            btnSearchCrop.Size = new Size(112, 34);
            btnSearchCrop.TabIndex = 2;
            btnSearchCrop.Text = "Search crop";
            btnSearchCrop.UseVisualStyleBackColor = true;
            btnSearchCrop.Click += btnSearchCrop_Click;
            // 
            // btnBuyCrop
            // 
            btnBuyCrop.Location = new Point(81, 255);
            btnBuyCrop.Name = "btnBuyCrop";
            btnBuyCrop.Size = new Size(112, 34);
            btnBuyCrop.TabIndex = 3;
            btnBuyCrop.Text = "Buy Crop";
            btnBuyCrop.UseVisualStyleBackColor = true;
            btnBuyCrop.Click += btnBuyCrop_Click;
            // 
            // dgvCrops
            // 
            dgvCrops.AllowUserToAddRows = false;
            dgvCrops.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCrops.Columns.AddRange(new DataGridViewColumn[] { colCropName, colQuantity, colPrice });
            dgvCrops.Location = new Point(403, 126);
            dgvCrops.MultiSelect = false;
            dgvCrops.Name = "dgvCrops";
            dgvCrops.ReadOnly = true;
            dgvCrops.RowHeadersVisible = false;
            dgvCrops.RowHeadersWidth = 62;
            dgvCrops.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCrops.Size = new Size(360, 225);
            dgvCrops.TabIndex = 4;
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
            // FarmerDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvCrops);
            Controls.Add(btnBuyCrop);
            Controls.Add(btnSearchCrop);
            Controls.Add(btnViewCrops);
            Controls.Add(lblHeading);
            Name = "FarmerDashboard";
            Text = "FarmerDashboard";
            ((System.ComponentModel.ISupportInitialize)dgvCrops).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Button btnViewCrops;
        private Button btnSearchCrop;
        private Button btnBuyCrop;
        private DataGridView dgvCrops;
        private DataGridViewTextBoxColumn colCropName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colPrice;
    }
}