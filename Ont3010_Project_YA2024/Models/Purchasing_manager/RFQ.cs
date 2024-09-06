namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class RFQ
    {
        public int RFQId { get; set; }  // Primary Key
        public DateTime IssueDate { get; set; }
        public DateTime ResponseDeadline { get; set; }

        public ICollection<Item> ItemsRequested { get; set; } // Navigation Property
    }
}
