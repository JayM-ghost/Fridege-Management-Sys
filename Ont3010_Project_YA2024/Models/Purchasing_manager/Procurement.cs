namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class Procurement
    {
        public int PurchaseRequestId { get; set; }  // Primary Key
        public int PurchaseRequestNo { get; set; }
        public string FridgeModel { get; set; }
        public int Capacity { get; set; }
        public string Quantity { get; set; }
        public int Code { get; set; }

        public string Urgency { get; set; }
        public string Justification { get; set; }
        public string ApprovalStatus { get; set; }

        public ICollection<Item> RequestedItems { get; set; } // Navigation Property
    }
}
