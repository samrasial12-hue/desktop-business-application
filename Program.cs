using System;
using System.IO;
using System.Windows.Forms;

using AgriculturalManagementSystem.Crops;
using AgriculturalManagementSystem.History;
using AgriculturalManagementSystem.forms;

namespace AgriculturalManagementSystem
{
    internal class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string dataFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            Directory.CreateDirectory(dataFolder);

            CropRepository cropRepository =
                new CropRepository(Path.Combine(dataFolder, "crops.txt"));

            HistoryRepository historyRepository =
                new HistoryRepository(Path.Combine(dataFolder, "history.txt"));

            CropService cropService =
                new CropService(cropRepository, historyRepository);

            HistoryService historyService =
                new HistoryService(historyRepository);

            Application.Run(
                new LoginForm(cropService, historyService)
            );
        }
    }
}
