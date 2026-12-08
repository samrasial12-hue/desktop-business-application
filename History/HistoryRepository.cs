using System.Collections.Generic;
using System.IO;

namespace AgriculturalManagementSystem.History
{
    public class HistoryRepository
    {
        private string filePath;
        public HistoryRepository(string filePath)
        {
            this.filePath = filePath;
            string folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);
        }
        public void AddHistory(string action)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine(action + "|" + System.DateTime.Now);
            }
        }
        public List<HistoryEntry> GetHistory()
        {
            List<HistoryEntry> history = new List<HistoryEntry>();
            if (!File.Exists(filePath))
                return history;

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 2)
                        history.Add(new HistoryEntry(parts[0], parts[1]));
                }
            }
            return history;
        }
    }
}
