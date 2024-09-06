using Ont3010_Project_YA2024.Models.CustomerLiaison;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ont3010_Project_YA2024.Models.InventoryLiaison
{
    public class PurchaseRequest
    {
        [Key]
        public int PurchaseRequestId { get; set; }

        [Required(ErrorMessage = "Fridge Type is required.")]
        [ForeignKey(nameof(Fridge))]
        public int FridgeId { get; set; }

        [Required(ErrorMessage = "Capacity is required.")]
        [StringLength(50, ErrorMessage = "Capacity cannot exceed 50 characters.")]
        public string Capacity { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Urgency is required.")]
        [StringLength(20, ErrorMessage = "Urgency cannot exceed 20 characters.")]
        public string Urgency { get; set; }

        [Required(ErrorMessage = "Justification is required.")]
        [StringLength(500, ErrorMessage = "Justification cannot exceed 500 characters.")]
        public string Justification { get; set; }

        [Required]
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Created By")]
        public string CreatedBy { get; set; }

        // Navigation property
        public virtual Fridge Fridge { get; set; }
    }
}