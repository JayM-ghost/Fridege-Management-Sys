
using Ont3010_Project_YA2024.Models.CustomerLiaison;
using Ont3010_Project_YA2024.Models.CustomerReport;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ont3010_Project_YA2024.Models.FaultTechnician
{
    public class FaultTech
    {
        [Key]
        public int TechnicianId { get; set; }

        [Required]
        [Display(Name ="Technician Name")]
        public string TechnicianName { get; set; }
      
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public int ReportId { get; set; }
        public Report Report { get; set; }

    }
}
