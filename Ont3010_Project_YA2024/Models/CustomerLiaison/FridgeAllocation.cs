using Ont3010_Project_YA2024.Models.InventoryLiaison;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ont3010_Project_YA2024.Models.CustomerLiaison
{
    public class FridgeAllocation
    {
        [Key]
        public int FridgeAllocationId { get; set; }

        [Required(ErrorMessage = "Customer is required.")]
        [ForeignKey("Customer")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Fridge is required.")]
        [ForeignKey("Fridge")]
        [Display(Name = "Fridge")]
        public int FridgeId { get; set; }

        [Required(ErrorMessage = "Allocation Date is required.")]
        [Display(Name = "Allocation Date")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(FridgeAllocation), "ValidateAllocationDate")]
        public DateTime AllocationDate { get; set; }

        [Required]
        [Range(1, 120, ErrorMessage = "Duration must be between 1 and 120 months.")]
        [Display(Name = "Duration (in months)")]
        public int Duration { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }



        [StringLength(500, ErrorMessage = "Special Instructions cannot exceed 500 characters.")]
        [Display(Name = "Special Instructions")]
        public string SpecialInstructions { get; set; }

        public bool IsProcessed { get; set; } = false;
        [Required]
        [Display(Name = "Created Date")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Created By")]
        public string CreatedBy { get; set; }
       
        public Customer Customer { get; set; }
        public Fridge Fridge { get; set; }

        public virtual ICollection<ProcessAllocation> ProcessAllocations { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public static ValidationResult ValidateAllocationDate(DateTime date, ValidationContext context)
        {
            if (date < DateTime.Today)
            {
                return new ValidationResult("Allocation Date cannot be in the past.");
            }
            return ValidationResult.Success;
        }

    }
}