using Ont3010_Project_YA2024.Models.CustomerLiaison;
using Ont3010_Project_YA2024.Models.InventoryLiaison;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ont3010_Project_YA2024.Models.CustomerReport
{
    public class Report
    {

        [Key]
        public int reportId { get; set; }

        [Required]
        [Display(Name = "Date reported")]
        [DataType(DataType.Date)]
        public DateTime? dateReported { get; set; }

        [Required]
        [Display(Name = "Desribe fault in detail:")]
        public string faultDescription { get; set; }

        // Navigation property for Customer

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public bool IsDeleted { get; set; } = false;
        public int FridgeId { get; set; }
        [ForeignKey("FridgeId")]
        public Fridge Fridge { get; set; }
    }
}
