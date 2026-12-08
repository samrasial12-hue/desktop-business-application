using System;
using AgriculturalManagementSystem.Crops;
namespace AgriculturalManagementSystem.Users
{
    public class FarmerUI
    {
        private CropUI cropUI;

        public FarmerUI(CropService cropService)
        {
            cropUI = new CropUI(cropService);
        }
        public void ShowMenu()
        {
            string choice;
            do
            {
                Console.WriteLine("\n--- Farmer Menu ---");
                Console.WriteLine("1. View Crops");
                Console.WriteLine("2. Search Crop");
                Console.WriteLine("3. Buy Crop");
                Console.WriteLine("0. Logout");
                Console.Write("Select option: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": cropUI.ViewCrops(); break;
                    case "2": cropUI.SearchCrop(); break;
                    case "3": cropUI.BuyCrop(); break;
                    case "0": Console.WriteLine("Logged out."); break;
                    default: Console.WriteLine("Invalid option."); break;
                }
            } while (choice != "0");
        }
    }
}
