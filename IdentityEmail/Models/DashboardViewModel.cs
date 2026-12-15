using System;
using System.Collections.Generic;

namespace IdentityEmail.Models
{
    public class DailyTrafficPoint
    {
        public DateTime Date { get; set; }
        public string Label { get; set; } = string.Empty;
        public int IncomingCount { get; set; }
        public int OutgoingCount { get; set; }
    }

    public class CategoryChartItem
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int Count { get; set; }
        public string ColorHex { get; set; } = "#7A7F85";
    }

    public class DashboardViewModel
    {
        public int SelectedDays { get; set; } = 7;

        public int InboxCount { get; set; }
        public int SentCount { get; set; }
        public int UnreadCount { get; set; }
        public int StarredCount { get; set; }
        public int DraftCount { get; set; }
        public int DeletedCount { get; set; }

        public int ReadInboxCount { get; set; }
        public int UnreadInboxCount { get; set; }

        public List<DailyTrafficPoint> ActiveTrafficDays { get; set; } = new List<DailyTrafficPoint>();
        public List<CategoryChartItem> CategoryDistribution { get; set; } = new List<CategoryChartItem>();
    }
}