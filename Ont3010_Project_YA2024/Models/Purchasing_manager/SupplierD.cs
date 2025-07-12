using Ont3010_Project_YA2024.Models.admin;
using Ont3010_Project_YA2024.Models.InventoryLiaison;
using System.ComponentModel.DataAnnotations;

namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class SupplierD
    {
        [Key]
        public int SupplierId { get; set; }  // Primary Key

        [Required(ErrorMessage = "Supplier Name is required")]
        [StringLength(100, ErrorMessage = "Supplier Name cannot exceed 100 characters")]
        public string SupplierName { get; set; }

        [Required(ErrorMessage = "Phone Number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone Number must be exactly 10 digits")]
        public int PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address format")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "Legal Status is required")]
        public string LegalStatus { get; set; }

        [Required(ErrorMessage = "Street Address is required")]
        public string StreetAddress { get; set; }

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }

        [Required(ErrorMessage = "Code is required")]
        [Range(1000, 9999, ErrorMessage = "Code must be a 4-digit number")]
        public int Code { get; set; }

        [Required(ErrorMessage = "Province is required")]
        public string Province { get; set; }

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; }

        public string Title { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Alternative Phone Number must be exactly 10 digits")]
        public int AlternnativePhoneNumber { get; set; }

        [Required(ErrorMessage = "Business Role is required")]
        public string BusinessRole { get; set; }

        [Required]
        [StringLength(256)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name ="Created By:")]
        public string? CreatedBy { get; set; }
        // Navigation property
        public ICollection<RFQ> RFQs { get; set; }  = new List<RFQ>();  
        public ICollection<PurchaseRequest> PurchaseRequests { get; set; }
        public ICollection<Quotation> Quotations { get; set; } // Navigation Property
        public ICollection<DeliveryNote> DeliveryNotes { get; set; } // Navigation Property
    }
}
