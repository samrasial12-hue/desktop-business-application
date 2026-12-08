using System;
using System.Collections.Generic;
using System.Linq;
using AgriculturalManagementSystem.History;

namespace AgriculturalManagementSystem.Crops
{
    public class CropService
    {
        private CropRepository cropRepository;
        private HistoryRepository historyRepository;

        public CropService(CropRepository cropRepository, HistoryRepository historyRepository)
        {
            this.cropRepository = cropRepository;
            this.historyRepository = historyRepository;
        }

        public List<Crop> GetAllCrops()
        {
            return cropRepository.GetAllCrops();
        }

        public bool AddCrop(string name, int quantity, float price)
        {
            if (string.IsNullOrWhiteSpace(name) || quantity < 0 || price < 0)
                return false;

            List<Crop> crops = cropRepository.GetAllCrops();
            if (crops.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                return false;

            crops.Add(new Crop(name, quantity, price));
            cropRepository.SaveAllCrops(crops);
            historyRepository.AddHistory("Crop added: " + name);
            return true;
        }

        public bool UpdateCrop(string name, int quantity, float price)
        {
            List<Crop> crops = cropRepository.GetAllCrops();
            Crop crop = crops.Find(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (crop == null || quantity < 0 || price < 0)
                return false;

            crop.Quantity = quantity;
            crop.Price = price;
            cropRepository.SaveAllCrops(crops);
            historyRepository.AddHistory("Crop updated: " + name);
            return true;
        }

        public bool DeleteCrop(string name)
        {
            List<Crop> crops = cropRepository.GetAllCrops();
            Crop crop = crops.Find(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (crop == null)
                return false;

            crops.Remove(crop);
            cropRepository.SaveAllCrops(crops);
            historyRepository.AddHistory("Crop deleted: " + name);
            return true;
        }

        public List<Crop> SearchCrop(string name)
        {
            return cropRepository.GetAllCrops()
                .FindAll(c => c.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public bool BuyCrop(string name, int quantity)
        {
            if (quantity <= 0)
                return false;

            List<Crop> crops = cropRepository.GetAllCrops();
            Crop crop = crops.Find(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (crop == null || crop.Quantity < quantity)
                return false;

            crop.Quantity -= quantity;
            cropRepository.SaveAllCrops(crops);
            historyRepository.AddHistory("Crop purchased: " + name + ", Quantity: " + quantity);
            return true;
        }
    }
}
