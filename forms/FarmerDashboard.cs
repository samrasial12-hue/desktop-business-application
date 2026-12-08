
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AgriculturalManagementSystem.Crops;
using AgriculturalManagementSystem.Utilities;

namespace AgriculturalManagementSystem.forms
{
    public partial class FarmerDashboard : Form
    {
        private CropService cropService;

        public FarmerDashboard(CropService cropService)
        {
            InitializeComponent();

            this.cropService = cropService;

            LoadCrops();
        }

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

        private void btnViewCrops_Click(object sender, EventArgs e)
        {
            LoadCrops();
        }

        private void btnSearchCrop_Click(object sender, EventArgs e)
        {
            try
            {
                string name = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Crop Name:",
                    "Search Crop"
                );

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Please enter crop name.");
                    return;
                }

                List<Crop> crops = cropService.SearchCrop(name);

                dgvCrops.Rows.Clear();

                foreach (Crop crop in crops)
                {
                    dgvCrops.Rows.Add(
                        crop.Name,
                        crop.Quantity,
                        crop.Price
                    );
                }

                if (crops.Count == 0)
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

        private void btnBuyCrop_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCrops.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a crop first.");
                    return;
                }

                string cropName = dgvCrops.SelectedRows[0].Cells[0].Value.ToString();

                string quantityText = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter Quantity to Buy:",
                    "Buy Crop"
                );

                if (!int.TryParse(quantityText, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity.");
                    return;
                }

                bool purchased = cropService.BuyCrop(cropName, quantity);

                if (purchased)
                {
                    MessageBox.Show("Crop purchased successfully.");
                    LoadCrops();
                }
                else
                {
                    MessageBox.Show("Purchase failed. Crop may not exist or available quantity is insufficient.");
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + Environment.NewLine + ex.StackTrace);
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblHeading_Click(object sender, EventArgs e)
        {
        }
    }
}
