using System;

namespace AgriculturalManagementSystem.History
{
    public class HistoryUI
    {
        private HistoryService historyService;
        public HistoryUI(HistoryService historyService)
        {
            this.historyService = historyService;
        }
        public void ViewHistory()
        {
            var history = historyService.GetHistory();
            Console.WriteLine("\n--- Activity History ---");
            if (history.Count == 0)
                Console.WriteLine("No history available.");

            foreach (var entry in history)
                Console.WriteLine(entry.Date + " - " + entry.Action);
        }
    }
}
