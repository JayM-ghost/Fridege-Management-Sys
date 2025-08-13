using Ont3010_Project_YA2024.Models.InventoryLiaison;
using System.ComponentModel.DataAnnotations;

namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class RFQ
    {
        [Key]
        public int RFQId { get; set; } // Primary Key

        [Required]
        public int PurchaseRequestId { get; set; } // Foreign Key to PurchaseRequest

        [Required]
        public int SupplierId { get; set; } // Foreign Key to Supplier
        public SupplierD Supplier { get; set; } // Reference to Supplier

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public string Status { get; set; } = "Processed"; // Default status when created

        // Navigation Properties
        public PurchaseRequest PurchaseRequest { get; set; } // Reference to PurchaseRequest
        public decimal Price { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Timestamp when the RFQ is created
    }

}

