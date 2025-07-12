using System.ComponentModel.DataAnnotations;

namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
  
public class DeliveryNote
    {
        [Key]
        public int DeliveryNoteId { get; set; }

        [Required(ErrorMessage = "Order Number is required.")]
        [StringLength(50, ErrorMessage = "Order Number cannot exceed 50 characters.")]
        public string OrderNumber { get; set; }

        [Required(ErrorMessage = "Supplier Name is required.")]
        [StringLength(100, ErrorMessage = "Supplier Name cannot exceed 100 characters.")]
        public string SupplierName { get; set; }

        [Required(ErrorMessage = "Supplier Address is required.")]
        public string SupplierAddress { get; set; }

        [Required(ErrorMessage = "Recipient Name is required.")]
        [StringLength(100, ErrorMessage = "Recipient Name cannot exceed 100 characters.")]
        public string RecipientName { get; set; }

        [Required(ErrorMessage = "Recipient Address is required.")]
        public string RecipientAddress { get; set; }

        [Required(ErrorMessage = "Delivery Date is required.")]
        [DataType(DataType.Date)]
        public DateTime DeliveryDate { get; set; }

        public string ItemDescription { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        [Required(ErrorMessage = "Unit Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit Price must be greater than 0.")]
        public decimal UnitPrice { get; set; }

        public decimal TotalPrice => Quantity * UnitPrice; // Calculated property

        [StringLength(200, ErrorMessage = "Payment Terms cannot exceed 200 characters.")]
        public string PaymentTerms { get; set; }

        [StringLength(500, ErrorMessage = "Delivery Instructions cannot exceed 500 characters.")]
        public string DeliveryInstructions { get; set; }


        [DataType(DataType.Date)]
        public DateTime DateOfIssue { get; set; } = DateTime.Now; // Default to current date

       
    }

}

