using Ont3010_Project_YA2024.Models.Purchasing_manager;
using System.ComponentModel.DataAnnotations;

namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class PurchaseOrder
    {
        [Key]
    
        public int PurchaseOrderId { get; set; }

        [Required(ErrorMessage = "Quotation Number is required.")]
        [Display(Name = "Quotation Number")]
        public string QuotationNumber { get; set; }

        [Required(ErrorMessage = "Supplier Name is required.")]
        [Display(Name = "Supplier Name")]
        public string SupplierName { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Contact Number is required.")]
        [RegularExpression(@"^(\+27|0)[6-8][0-9]{8}$", ErrorMessage = "Please enter a valid South African phone number.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; }

        [Required(ErrorMessage = "Item Description is required.")]
        [Display(Name = "Item Description")]
        public string ItemDescription { get; set; }

        [Required(ErrorMessage = "Quoted Price is required.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Quoted Price")]
        public decimal QuotedPrice { get; set; }

        [Required(ErrorMessage = "Date Created is required.")]
        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;
    }
}
