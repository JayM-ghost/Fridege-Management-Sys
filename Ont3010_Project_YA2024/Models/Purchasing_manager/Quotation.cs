using Ont3010_Project_YA2024.Models;

namespace Ont3010_Project_YA2024.Models.Purchasing_manager

{
    public class Quotation
    {
        public int QuotationId { get; set; }  // Primary Key
        public int FridgeModel { get; set; }  // Foreign Key
        public int RFQId { get; set; }  // Foreign Key     
        public decimal QuotedPrice { get; set; }
        public string Terms { get; set; }

        public Supplier Supplier { get; set; } // Navigation Property
        public RFQ RFQ { get; set; } // Navigation Property

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
    