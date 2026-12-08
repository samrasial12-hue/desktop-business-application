using System;
using AgriculturalManagementSystem.History;

namespace AgriculturalManagementSystem.Crops
{
    public class CropUI
    {
        private CropService cropService;

        public CropUI(CropService cropService)
        {
            this.cropService = cropService;
        }

        public void AddCrop()
        {
            Console.Write("Enter crop name: ");
            string name = Console.ReadLine();
            Console.Write("Enter quantity (kg): ");
            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }
            Console.Write("Enter price: ");
            float price;
            if (!float.TryParse(Console.ReadLine(), out price))
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            if (cropService.AddCrop(name, quantity, price))
                Console.WriteLine("Crop added successfully.");
            else
                Console.WriteLine("Crop could not be added. Check the details or duplicate name.");
        }

        public void ViewCrops()
        {
            var crops = cropService.GetAllCrops();
            Console.WriteLine("\n--- Crop List ---");
            if (crops.Count == 0)
                Console.WriteLine("No crops found.");

            foreach (var crop in crops)
                Console.WriteLine("Name: " + crop.Name + " | Quantity: " + crop.Quantity + " kg | Price: " + crop.Price);
        }

        public void UpdateCrop()
        {
            Console.Write("Enter crop name to update: ");
            string name = Console.ReadLine();
            Console.Write("Enter new quantity: ");
            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }
            Console.Write("Enter new price: ");
            float price;
            if (!float.TryParse(Console.ReadLine(), out price))
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Console.WriteLine(cropService.UpdateCrop(name, quantity, price) ? "Crop updated." : "Crop not found or invalid details.");
        }

        public void DeleteCrop()
        {
            Console.Write("Enter crop name to delete: ");
            string name = Console.ReadLine();
            Console.WriteLine(cropService.DeleteCrop(name) ? "Crop deleted." : "Crop not found.");
        }

        public void SearchCrop()
        {
            Console.Write("Enter crop name to search: ");
            string name = Console.ReadLine();
            var crops = cropService.SearchCrop(name);
            foreach (var crop in crops)
                Console.WriteLine(crop.Name + " | " + crop.Quantity + " kg | " + crop.Price);
            if (crops.Count == 0)
                Console.WriteLine("No matching crop found.");
        }

        public void BuyCrop()
        {
            Console.Write("Enter crop name: ");
            string name = Console.ReadLine();
            Console.Write("Enter quantity to buy: ");
            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }
            Console.WriteLine(cropService.BuyCrop(name, quantity) ? "Purchase successful." : "Crop unavailable or insufficient stock.");
        }
    }
}
