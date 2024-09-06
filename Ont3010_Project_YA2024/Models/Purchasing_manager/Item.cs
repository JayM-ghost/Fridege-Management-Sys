namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class Item
    {
        public int ItemId { get; set; }  // Primary Key
        public string Name { get; set; }
        public int Quantity { get; set; }

        public int PurchaseRequestId { get; set; }  // Foreign Key
        public Procurement PurchaseRequest { get; set; } // Navigation Property
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
       public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
