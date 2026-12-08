using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AgriculturalManagementSystem.Crops;
using AgriculturalManagementSystem.History;
using AgriculturalManagementSystem.Utilities;

namespace AgriculturalManagementSystem.forms
{
    public partial class AdminDashboard : Form
    {
        private CropService cropService;
        private HistoryService historyService;

        public AdminDashboard(CropService cropService, HistoryService historyService)
        {
            InitializeComponent();

            this.cropService = cropService;
            this.historyService = historyService;

            LoadCrops();
        }

        // Load all crops in DataGridView
        private void LoadCrops()
        {
            try
            {
                List<Crop> crops = cropService.GetAllCrops();

                dgvCrops.Rows.Clear();

                foreach (Crop crop in crops)
                {
                    dgvCrops.Rows.Add(
                        crop.Name,
                        crop.Quantity,
                        crop.Price
                    );
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + Environment.NewLine + ex.StackTrace);
                MessageBox.Show("Error loading crops: " + ex.Message);
            }
        }

        // Add Crop
        private void btnAddCrop_Click(object sender, EventArgs e)
        {
            try
            {
                string name = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Crop Name:",
                    "Add Crop"
                );

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Crop name is required.");
                    return;
                }

                string quantityText = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Crop Quantity:",
                    "Add Crop"
                );

                if (!int.TryParse(quantityText, out int quantity))
                {
                    MessageBox.Show("Please enter a valid quantity.");
                    return;
                }

                string priceText = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Crop Price:",
                    "Add Crop"
                );

                if (!float.TryParse(priceText, out float price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }

                bool added = cropService.AddCrop(name, quantity, price);

                if (added)
                {
                    MessageBox.Show("Crop added successfully.");
                    LoadCrops();
                }
                else
                {
                    MessageBox.Show("Crop could not be added. It may already exist or the values are invalid.");
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + Environment.NewLine + ex.StackTrace);
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // View Crops
        private void btnViewCrops_Click(object sender, EventArgs e)
        {
            LoadCrops();
        }

        // Update Crop
        private void btnUpdateCrop_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCrops.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a crop first.");
                    return;
                }

                string oldName = dgvCrops.SelectedRows[0].Cells[0].Value.ToString();

                string quantityText = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter New Quantity:",
                    "Update Crop"
                );

                if (!int.TryParse(quantityText, out int quantity))
                {
                    MessageBox.Show("Please enter a valid quantity.");
                    return;
                }

                string priceText = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter New Price:",
                    "Update Crop"
                );

                if (!float.TryParse(priceText, out float price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }

                bool updated = cropService.UpdateCrop(oldName, quantity, price);

                if (updated)
                {
                    MessageBox.Show("Crop updated successfully.");
                    LoadCrops();
                }
                else
                {
                    MessageBox.Show("Crop could not be updated. Check the quantity and price.");
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + Environment.NewLine + ex.StackTrace);
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Delete Crop
        private void btnDeleteCrop_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCrops.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a crop first.");
                    return;
                }

                string cropName = dgvCrops.SelectedRows[0].Cells[0].Value.ToString();

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete " + cropName + "?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    bool deleted = cropService.DeleteCrop(cropName);

                    if (deleted)
                    {
                        MessageBox.Show("Crop deleted successfully.");
                        LoadCrops();
                    }
                    else
                    {
                        MessageBox.Show("Crop could not be deleted.");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + Environment.NewLine + ex.StackTrace);
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Search Crop
        private void btnSearchCrop_Click(object sender, EventArgs e)
        {
            try
            {
                string cropName = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Crop Name to Search:",
                    "Search Crop"
                );

                if (string.IsNullOrWhiteSpace(cropName))
                {
                    MessageBox.Show("Please enter a crop name.");
                    return;
                }

                List<Crop> crops = cropService.SearchCrop(cropName);

                if (crops.Count > 0)
                {
                    string result = "Crop Found!\n\n";

                    foreach (Crop crop in crops)
                    {
                        result += "Name: " + crop.Name + "\n";
                        result += "Quantity: " + crop.Quantity + "\n";
                        result += "Price: " + crop.Price + "\n\n";
                    }

                    MessageBox.Show(result);
                }
                else
                {
                    MessageBox.Show("Crop not found.");
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + Environment.NewLine + ex.StackTrace);
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            try
            {
                List<HistoryEntry> history = historyService.GetHistory();

                string result = "AGRICULTURAL MANAGEMENT SYSTEM - HISTORY\n\n";

                if (history.Count == 0)
                {
                    MessageBox.Show("No history records found.");
                    return;
                }

                foreach (HistoryEntry entry in history)
                {
                    result += "Action: " + entry.Action + "\n";
                    result += "Date: " + entry.Date + "\n";
                    result += "-----------------------------\n";
                }

                MessageBox.Show(result, "History Records");
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + Environment.NewLine + ex.StackTrace);
                MessageBox.Show("Error loading history: " + ex.Message);
            }
        }
        
           
        

        private void lblHeading_Click(object sender, EventArgs e)
        {
        }

        private void button6_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }
    }
}
