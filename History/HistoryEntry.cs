namespace AgriculturalManagementSystem.History
{
    public class HistoryEntry
    {
        public string Action { get; set; }
        public string Date { get; set; }
        public HistoryEntry()
        {
        }
        public HistoryEntry(string action, string date)
        {
            Action = action;
            Date = date;
        }
    }
}
