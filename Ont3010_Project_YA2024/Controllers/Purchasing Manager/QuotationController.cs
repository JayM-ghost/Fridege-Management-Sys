using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Models.admin;
using Ont3010_Project_YA2024.Models.Purchasing_manager;
using System.Security.Claims;

namespace Ont3010_Project_YA2024.Controllers.Purchasing_Manager
{
    public class QuotationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuotationController(ApplicationDbContext context, BusinessService businessService)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value; // Get the user's role from claims

            ViewData["Layout"] = userRole switch
            {
                "Purchasing Manager" => "~/Views/Shared/_PurchasingManagerLayout.cshtml",
                "Supplier" => "~/Views/Shared/_SupplierLayout.cshtml",
                _ => "~/Views/Shared/_DefaultLayout.cshtml" // Default layout for other roles
            };

            try
            {
                var quotations = await _context.Quotations
                    .Include(q => q.RFQ) // Assuming you want RFQ details
                    .Include(q => q.RFQ.PurchaseRequest) // Including purchase request details
                    .ToListAsync(); // Fetch all quotations

                return View(quotations);
            }
            catch (Exception ex)
            {
                // Log the exception
                // Redirect to an error page or show a user-friendly message
                return View("Error");
            }
        }
        // GET: Quotation/Details/5
        public async Task<IActionResult> Details(int id)
        {
            // Fetch the quotation along with associated RFQ and PurchaseRequest details
            var quotation = await _context.Quotations
                .Where(q => q.QuotationId == id)
                .Select(q => new
                {
                    q.QuotationId,
                    q.CreatedDate,
                    q.UpdatedBy,
                    q.UpdatedDate,
                    q.RFQId,
                    RFQStatus = q.RFQ.Status,
                    q.RFQ.PurchaseRequestId,
                    PurchaseRequestDetails = q.RFQ.PurchaseRequest.Justification
                })
                .FirstOrDefaultAsync();

            if (quotation == null)
            {
                return NotFound(); // Ensure the quotation exists
            }

            return View(quotation); // Pass the quotation to the view
        }
    }
}


