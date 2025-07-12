using Ont3010_Project_YA2024.Models.CustomerLiaison;
using Ont3010_Project_YA2024.Models.CustomerReport;
using Ont3010_Project_YA2024.Models.FaultTechnician;
using Ont3010_Project_YA2024.Models.InventoryLiaison;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ont3010_Project_YA2024.Models.CustomerReport
{

    public class Report
    {
        [Key]
        public int ReportId { get; set; }

        [Required]
        [Display(Name = "Date Reported")]
        [DataType(DataType.Date)]
        public DateTime DateReported { get; set; } = DateTime.Now;

        // Foreign key for Fridge
        [Required]
        public int FridgeId { get; set; }

        // Navigation property for the related Fridge
        [ForeignKey("FridgeId")]
        public Fridge Fridge { get; set; }

        // Fridge Model Type (auto-filled based on selected Fridge)
        [Required]
        [Display(Name = "Model Type")]
        public string ModelType { get; set; }

        [Required(ErrorMessage = "Please select a Serial Number.")]
        [Display(Name = "Serial Number")]
        public string SerialNumber { get; set; }

        [Required]
        [Display(Name = "Describe Fault in Detail")]
        public string FaultDescription { get; set; }

        [Required]
        [Display(Name = "Has the fridge been repaired before?")]
        public bool HasBeenRepairedBefore { get; set; }

        [Required]
        [Display(Name = "Warranty End Date")]
        [DataType(DataType.Date)]
        public DateTime? WarrantyEndDate { get; set; }

        [Display(Name = "Assigned Technician")]
        public string TechnicianName { get; set; } = "N/A";

        [Display(Name = "Technician Diagnosis")]
        public string TechnicianDiagnosis { get; set; } = "N/A";

        [Display(Name = "Appointment Date")]
        [DataType(DataType.Date)]
        public DateTime? AppointmentDate { get; set; }

        [Display(Name = "Estimated Repair Date")]
        [DataType(DataType.Date)]
        public DateTime? EstimatedRepairDate { get; set; }
    

        [Display(Name = "Status")]
        public string Status { get; set; } = "Pending";

        public int TechnicianId { get; set; }
        public FaultTech FaultTech { get; set; }

        // Foreign Key for Customer
        public int CustomerId { get; set; }

        // Navigation property for Customer
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
    }

}
