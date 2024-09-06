using System.ComponentModel.DataAnnotations;

namespace Ont3010_Project_YA2024.Models.FaultTechnician
{
    public class FaultTech
    {
        [Key]
        public int FaultTechId { get; set; }

        [Required]
        [Display(Name ="Technician Name")]
        public string TechnicianName { get; set; }

        [Required]
        [Display(Name ="Fault Diagnosis")]
        public string TechnicianDiagnosis { get; set;}

        [Required]
        [Display(Name ="Report Status")]
        public string ReportStatus { get; set;}

        [Required]
        [Display(Name ="Appointment Date")]
        public DateTime? AppointmentDate { get; set; }
    
    }
}
