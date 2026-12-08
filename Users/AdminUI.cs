using System;
using AgriculturalManagementSystem.Crops;
using AgriculturalManagementSystem.History;

namespace AgriculturalManagementSystem.Users
{
    public class AdminUI
    {
        private CropUI cropUI;
        private HistoryUI historyUI;

        public AdminUI(CropService cropService, HistoryService historyService)
        {
            cropUI = new CropUI(cropService);
            historyUI = new HistoryUI(historyService);
        }
        public void ShowMenu()
        {
            string choice;
            do
            {
                Console.WriteLine("\n--- Admin Menu ---");
                Console.WriteLine("1. Add Crop");
                Console.WriteLine("2. View Crops");
                Console.WriteLine("3. Update Crop");
                Console.WriteLine("4. Delete Crop");
                Console.WriteLine("5. Search Crop");
                Console.WriteLine("6. View History");
                Console.WriteLine("0. Logout");
                Console.Write("Select option: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": cropUI.AddCrop(); break;
                    case "2": cropUI.ViewCrops(); break;
                    case "3": cropUI.UpdateCrop(); break;
                    case "4": cropUI.DeleteCrop(); break;
                    case "5": cropUI.SearchCrop(); break;
                    case "6": historyUI.ViewHistory(); break;
                    case "0": Console.WriteLine("Logged out."); break;
                    default: Console.WriteLine("Invalid option."); break;
                }
            } while (choice != "0");
        }
    }
}
