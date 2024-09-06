namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class DeliveryNote
    {
        public int DeliveryNoteId { get; set; }  // Primary Key
        public int PurchaseOrderId { get; set; }  // Foreign Key
        public DateTime DeliveryDate { get; set; }

        public PurchaseOrder PurchaseOrder { get; set; } // Navigation Property
        public ICollection<Item> DeliveryItems { get; set; } // Navigation Property

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
