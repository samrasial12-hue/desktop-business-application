using System.Collections.Generic;

namespace AgriculturalManagementSystem.History
{
    public class HistoryService
    {
        private HistoryRepository historyRepository;
        public HistoryService(HistoryRepository historyRepository)
        {
            this.historyRepository = historyRepository;
        }
        public List<HistoryEntry> GetHistory()
        {
            return historyRepository.GetHistory();
        }
    }
}
