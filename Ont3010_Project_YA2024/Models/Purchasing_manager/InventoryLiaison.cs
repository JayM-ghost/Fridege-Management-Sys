namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class InventoryLiaison
    {
        public int InventoryLiaisonId { get; set; }  // Primary Key
        public string Name { get; set; }
        public string Department { get; set; }

        public ICollection<Procurement> PurchaseRequests { get; set; } // Navigation Property

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
