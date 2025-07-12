using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ont3010_Project_YA2024.Controllers.Purchasing_Manager;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Ont3010_Project_YA2024.Controllers.FaultTechnician
{
    [Authorize(Roles = "Fault Technician")]
    public class FaultTechnicianController : BaseController 
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FaultTechnicianController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        public FaultTechnicianController(BusinessService businessService, 
            ApplicationDbContext context, ILogger<FaultTechnicianController> logger, UserManager<IdentityUser> userManager, INotificationService notificationService)
            : base(businessService, context, notificationService)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var employee = _context.Employees.SingleOrDefault(e => e.Email == User.Identity.Name);

            if (employee != null)
            {
                ViewData["FirstName"] = employee.FirstName;
                ViewData["LastName"] = employee.LastName;

                var technicianId = employee.EmployeeId;

                int unassignedReportsCount = _context.Reports.Count(r => r.TechnicianId == null || r.TechnicianId == 0);


                int assignedReportsCount = _context.Reports.Count(r => r.TechnicianId == technicianId &&
                                                                       (r.Status == "Pending" || r.Status == "In Progress"));

                int completedReportsCount = _context.Reports.Count(r => r.TechnicianId == technicianId && r.Status == "Repair Completed");


                ViewData["UnassignedReportsCount"] = unassignedReportsCount;
                ViewData["AssignedReportsCount"] = assignedReportsCount;
                ViewData["CompletedReportsCount"] = completedReportsCount;

                await EmployeeNotification();
                await SetLayoutData();
                return View();


            }

            await SetLayoutData();
            return View();
        }
        public async Task<IActionResult> ViewUnassignedReports()
        {
            var pendingUnassignedReports = await _context.Reports
                .Where(r => r.Status == "Pending" && (r.TechnicianId == null || r.TechnicianId == 0)) // Get reports with 'Pending' status and no assigned technician
                .ToListAsync();

            await EmployeeNotification();
            await SetLayoutData();
            return View(pendingUnassignedReports);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignSelectedReports(List<int> selectedReports)
        {
            // Check if any reports were selected
            if (selectedReports == null || !selectedReports.Any())
            {
                TempData["Error"] = "No reports were selected for assignment.";
                return RedirectToAction("ViewUnassignedReports");
            }


            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);


            var technician = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);
            if (technician == null)
            {
                return Forbid("Unauthorized access");
            }


            var pendingUnassignedReports = await _context.Reports
                .Where(r => r.Status == "Pending" && (r.TechnicianId == null || r.TechnicianId == 0))
                .ToListAsync();

            // Initialize a counter for successfully assigned reports
            int assignedCount = 0;

            // Assign the selected reports to the technician
            foreach (var reportId in selectedReports)
            {
                var report = pendingUnassignedReports.FirstOrDefault(r => r.ReportId == reportId);
                if (report != null)
                {
                    report.TechnicianId = technician.EmployeeId;
                    report.TechnicianName = $"{technician.FirstName} {technician.LastName}"; // Assign TechnicianName as FirstName LastName
                    assignedCount++;
                }
            }


            if (assignedCount > 0)
            {
                await _context.SaveChangesAsync();
                TempData["Message"] = $"{assignedCount} reports have been assigned to you.";
            }
            else
            {
                TempData["Error"] = "No reports were assigned. Please try again.";
            }

            await EmployeeNotification();
            await SetLayoutData();
            return RedirectToAction("AssignedReports"); 
        } 
        
        // View reports assigned to the logged-in technician
        public async Task<IActionResult> AssignedReports()
        {

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);


            var technician = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);
            if (technician == null)
            {
                return Forbid("Unauthorized access");
            }


            var assignedReports = await _context.Reports
                .Where(r => r.TechnicianId == technician.EmployeeId &&
                            (r.Status == "Pending" || r.Status == "In Progress"))
                .Include(r => r.Customer)
                .ToListAsync();

            await EmployeeNotification();
            await SetLayoutData();
            return View(assignedReports);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int reportId)
        {

            var report = await _context.Reports
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);

            if (report == null)
            {
                return NotFound();
            }

            await EmployeeNotification();
            await SetLayoutData();
            return View(report);
         
        }
        [HttpGet]
        public async Task<IActionResult> Process(int reportId)
        {
            var report = await _context.Reports
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);
            if (report == null)
            {
                return NotFound();
            }
            await EmployeeNotification();
            await SetLayoutData();
            return View(report); // Ensure you return the view with the report data
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(int reportId, string status, string diagnosis, DateTime? appointmentDate, DateTime? warrantyEndDate, DateTime? estimatedRepairDate)
        {
            var report = await _context.Reports.FindAsync(reportId);
            if (report == null)
            {
                return NotFound();
            }

            report.Status = status;
            report.TechnicianDiagnosis = diagnosis;
            report.AppointmentDate = appointmentDate;
            report.EstimatedRepairDate = estimatedRepairDate;

            if (warrantyEndDate.HasValue)
            {
                report.WarrantyEndDate = warrantyEndDate.Value;
            }

            try
            {
                await SetLayoutData();
                await _context.SaveChangesAsync();
                TempData["Message"] = "Report successfully processed.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "An error occurred while processing the report. Please try again.";
                return RedirectToAction("AssignedReports");
            }
            catch (Exception)
            {
                TempData["Error"] = "An unexpected error occurred. Please try again.";
                return RedirectToAction("AssignedReports");
            }

            await EmployeeNotification();
            await SetLayoutData();
            return RedirectToAction("AssignedReports");
        }
        [HttpGet]
        public async Task<IActionResult> CompletedReports()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            var technician = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);
            if (technician == null)
            {
                return Forbid("Unauthorized access");
            }

            var completedReports = await _context.Reports
                .Where(r => r.TechnicianId == technician.EmployeeId && r.Status == "Repair Completed")
                .Include(r => r.Customer)
                .ToListAsync();

            await EmployeeNotification();
            await SetLayoutData();
            return View(completedReports);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompletedReports(DateTime? startDate, DateTime? endDate)
        {

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);


            var technician = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);
            if (technician == null)
            {
                return Forbid("Unauthorized access");
            }


            var reportsQuery = _context.Reports
                .Where(r => r.TechnicianId == technician.EmployeeId && r.Status == "Repair Completed")
                .Include(r => r.Customer);


            if (startDate.HasValue && endDate.HasValue)
            {
                reportsQuery = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<Models.CustomerReport.Report, Models.CustomerLiaison.Customer>)reportsQuery.Where(r => r.AppointmentDate >= startDate && r.AppointmentDate <= endDate);
            }

            var completedReports = await reportsQuery.ToListAsync();

            await EmployeeNotification();
            await SetLayoutData();
            return View(completedReports);
        }
    }
}
