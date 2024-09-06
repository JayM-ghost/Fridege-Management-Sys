namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }  // Primary Key
        public int QuotationId { get; set; }  // Foreign Key
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; }

        public Quotation Quotation { get; set; } // Navigation Property
        public ICollection<DeliveryNote> DeliveryNotes { get; set; } // Navigation Property`
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
