using System.ComponentModel.DataAnnotations;

namespace Ont3010_Project_YA2024.Models.Purchasing_manager

{
    public class Quotation
    {
        [Key]
        public int QuotationId { get; set; }  // Primary Key

        public int RFQId { get; set; }  // Foreign Key
        public RFQ RFQ { get; set; } // Navigation Property
        public int SupplierId { get; set; }
        public SupplierD Supplier { get; set; } // Navigation Property
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}
