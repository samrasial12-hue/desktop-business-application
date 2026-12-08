using System;
using System.Collections.Generic;
using System.IO;

namespace AgriculturalManagementSystem.Crops
{
    public class CropRepository
    {
        private string filePath;

        public CropRepository(string filePath)
        {
            this.filePath = filePath;
            string folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);
        }

        public List<Crop> GetAllCrops()
        {
            List<Crop> crops = new List<Crop>();

            if (!File.Exists(filePath))
                return crops;

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 3)
                    {
                        string name = parts[0];
                        int quantity;
                        float price;

                        if (int.TryParse(parts[1], out quantity) &&
                            float.TryParse(parts[2], out price))
                        {
                            crops.Add(new Crop(name, quantity, price));
                        }
                    }
                }
            }
            return crops;
        }

        public void SaveAllCrops(List<Crop> crops)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                foreach (Crop crop in crops)
                    writer.WriteLine(crop.Name + "|" + crop.Quantity + "|" + crop.Price);
            }
        }
    }
}
