using System.ComponentModel.DataAnnotations;

namespace Ont3010_Project_YA2024.Models.CustomerReport
{
    public class NewFridgeRequest
    {

        [Key]
        public int newFridgeRequestId { get; set; }

        [Required]
        [Display(Name = "Aplication Date")]
        [DataType(DataType.Date)]
        public DateTime? dateApplied { get; set; }=DateTime.Now;

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int fridgeQuantity { get;set; }

        [Required]
        [Display(Name = "Fridge Model/Type")]
        public string fridgeType { get; set; }

        
        [StringLength(100, ErrorMessage = "Model/Type cannot be longer than 100 characters.")]
        [Display(Name = "Fridge Specifications")]
        public string fridgeSpecification { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}
