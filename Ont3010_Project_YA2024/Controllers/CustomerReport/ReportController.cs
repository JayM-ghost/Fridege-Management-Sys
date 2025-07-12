using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.CustomerReport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Ont3010_Project_YA2024.Controllers.FaultTechnician;
using Microsoft.AspNet.Identity;
using Ont3010_Project_YA2024.Data.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ont3010_Project_YA2024.Data.Notifications;

namespace Ont3010_Project_YA2024.Controllers.CustomerReport
{
    [Authorize(Roles = "Customer")]
    public class ReportController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public ReportController(BusinessService businessService, ApplicationDbContext context, INotificationService notificationService)
             : base(businessService, context, notificationService)
        {
            _context = context;
        }
       
        private int? GetCurrentCustomerId()
        {
            string currentUserEmail = User.Identity.Name;
            var isTechnician = _context.Employees.Any(e => e.Email == currentUserEmail);

            if (isTechnician)
            {
                // If the user is a Fault Technician, return null
                return null; 
            }
            var customer = _context.Customers
                                    .FirstOrDefault(c => c.EmailAddress == currentUserEmail);

         
            return customer?.CustomerId; 
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetLayoutData();
            var customerId = GetCurrentCustomerId();

            if (customerId == null)
            {
                TempData["Error"] = "Unauthorized access or Customer not found. Please log in.";
                return RedirectToAction("Index");
            }

            var fridges = _context.ProcessAllocations
                .Where(fa => fa.CustomerId == customerId.Value && fa.ApprovalStatus == "Approved")
                  .Select(fa => new
                   {
                    fa.Fridge.FridgeId,
                    fa.Fridge.SerialNumber,
                    fa.Fridge.ModelType,
                    fa.Fridge.WarrantyEndDate,
                    fa.ApprovalStatus
                    })
                    .ToList();

            // Pass the fridges via ViewBag
            ViewBag.Fridges = fridges;
          
            return View(new Report()); // Pass the Report model to the view
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Report report, int fridgeId, string serialNumber)
        {
            var customerId = GetCurrentCustomerId();
            if (customerId == null)
            {
                TempData["Error"] = "Unauthorized access or Customer not found. Please log in.";
                return RedirectToAction("Index");
            }

            // Check for null data
            if (string.IsNullOrEmpty(serialNumber))
            {
                TempData["Error"] = "Serial Number is required.";
                return View(report);
            }

            // Fetch the fridge details using the fridgeId and serialNumber
            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(f => f.FridgeId == fridgeId && f.SerialNumber == serialNumber);

            if (fridge == null)
            {
                TempData["Error"] = "Fridge not found.";
                return View(report);
            }

            // Set report fields
            report.CustomerId = customerId.Value;
            report.FridgeId = fridge.FridgeId;
            report.ModelType = fridge.ModelType; // Ensure this field is populated
            report.SerialNumber = fridge.SerialNumber;
            report.WarrantyEndDate = fridge.WarrantyEndDate;


            _context.Reports.Add(report);
            await _context.SaveChangesAsync();
            await SetLayoutData();
            TempData["Message"] = "Fault report created successfully.";
            return RedirectToAction(nameof(Index));
        }
        // GET: Reports/Delete/5
        public async Task<IActionResult> DeleteReport(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var report = await _context.Reports
                .FirstOrDefaultAsync(r => r.ReportId == id && r.CustomerId == GetCurrentCustomerId()); // Ensure the report belongs to the current customer
            if (report == null)
            {
                return NotFound();
            }

            return View(report); 
        }

        // POST: Reports/Delete/5
        [HttpPost, ActionName("DeleteReport")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> DeleteReport(int id)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report != null)
            {
                _context.Reports.Remove(report);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Report deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Error deleting the report.";
            }
            return RedirectToAction("Index");
        }
        // GET: EditCustomerReport
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Retrieve the report based on ReportId and the current customer's ID
            var report = await _context.Reports
                .FirstOrDefaultAsync(r => r.ReportId == id && r.CustomerId == GetCurrentCustomerId());

            // Check if the report exists
            if (report == null)
            {
                return NotFound();
            }


            var fridge = await _context.Fridges .FirstOrDefaultAsync(f => f.FridgeId == report.FridgeId && f.SerialNumber == report.SerialNumber);
            if (fridge != null)
            {
                report.ModelType = fridge.ModelType;
                report.WarrantyEndDate = fridge.WarrantyEndDate;
                report.SerialNumber = fridge.SerialNumber;
            }
            await SetLayoutData();
            return View(report); 
        }

        // POST: EditCustomerReport
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReportId,DateReported,FridgeId,ModelType,SerialNumber,FaultDescription,TechnicianId,TechnicianName,Status,TechnicianDiagnosis,AppointmentDate,HasBeenRepairedBefore,WarrantyEndDate")] Report report)
        {
           
            if (id != report.ReportId)
            {
                return NotFound();
            }

            // Fetch the original report from the database without tracking
            var originalReport = await _context.Reports.AsNoTracking().FirstOrDefaultAsync(r => r.ReportId == id);
            if (originalReport == null)
            {
                return NotFound();
            }

         
            bool isChanged = false;

            if (originalReport.ModelType != report.ModelType ||
                originalReport.FaultDescription != report.FaultDescription||
                originalReport.HasBeenRepairedBefore!= report.HasBeenRepairedBefore||
                originalReport.HasBeenRepairedBefore != report.HasBeenRepairedBefore ||
                originalReport.WarrantyEndDate != report.WarrantyEndDate)
            {
                isChanged = true; 
            }
           
            report.CustomerId = originalReport.CustomerId; // Maintain the original CustomerId

           
            if (!ModelState.IsValid)
            {
                if (isChanged)
                {
                    try
                    {
                        // Update the report in the database
                        _context.Update(report);
                        await _context.SaveChangesAsync();

                      
                        TempData["Message"] = "Successfully updated the report.";
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                    
                        if (!_context.Reports.Any(e => e.ReportId == id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw; 
                        }
                    }
                }
                else
                {
                   
                    TempData["Message"] = "No changes were made.";
                }

                return RedirectToAction(nameof(Index));
            }
            await SetLayoutData();

            return View(report);
        }




        // GET: IndexNewRequest
        public async Task<IActionResult> Index()
        {
            int? customerId = GetCurrentCustomerId();

            if (customerId == null)
            {
                // Handle the case where no customer is found or the user is unauthorized
                TempData["Error"] = "Unauthorized access or Customer not found. Please log in as a customer.";
                return RedirectToAction("Index");
            }

            var reports = await _context.Reports
                .Where(r => r.CustomerId == customerId.Value)
                .ToListAsync();
            await SetLayoutData();
            return View(reports);
        }
        // GET: Reports/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Fetch the report by ID and ensure it belongs to the current customer
            var report = await _context.Reports
                .FirstOrDefaultAsync(r => r.ReportId == id && r.CustomerId == GetCurrentCustomerId());

            if (report == null)
            {
                return NotFound();
            }

            await SetLayoutData();
            return View(report);
        }
    }
}
