using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Controllers.CustomerLiaison;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Data.Notifications;
using Ont3010_Project_YA2024.Models.InventoryLiaison;
using Ont3010_Project_YA2024.Models.Purchasing_manager;

namespace Ont3010_Project_YA2024.Controllers.Purchasing_Manager
{
    public class PurchasingManagerController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PurchasingManagerController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        public PurchasingManagerController(BusinessService businessService, ApplicationDbContext context
            , ILogger<PurchasingManagerController> logger, UserManager<IdentityUser> userManager, INotificationService notificationService)
            : base(businessService, context, notificationService)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            await SetLayoutData();
            return View();
        }
        // View all unassigned purchase requests
        public async Task<IActionResult> ViewUnassignedRequests()
        {
            var pendingRequests = await _context.PurchaseRequests
                                            .Where(pr => pr.Status == RequestStatus.Pending)
                                            .ToListAsync();

            await SetLayoutData();
            return View(pendingRequests);
        }
        public async Task<IActionResult> ViewRequestDetails(int requestId)
        {
            // Fetch the purchase request by ID and ensure the status is "Pending"
            var purchaseRequest = await _context.PurchaseRequests
                                       .FirstOrDefaultAsync(pr => pr.PurchaseRequestId == requestId && pr.Status == RequestStatus.Pending);

            if (purchaseRequest == null)
            {
                return NotFound();
            }

            await SetLayoutData();
            return View(purchaseRequest);
        }
        // GET: ProcessRequest
        [HttpGet]
        public async Task<IActionResult> ProcessRequest(int purchaseRequestId)
        {
            // Fetch the purchase request by ID
            var request = await _context.PurchaseRequests.FindAsync(purchaseRequestId);
            if (request == null)
            {
                return NotFound(); // Ensure the request exists
            }

            // Fetch suppliers and collect by SupplierName
            var suppliers = await _context.Suppliers
                                          .Select(s => new
                                          {
                                              s.SupplierId,
                                              s.SupplierName
                                          })
                                          .ToListAsync();

            // Populate the dropdown with supplier names
            ViewBag.Suppliers = new SelectList(suppliers, "SupplierId", "SupplierName");

            // Store the purchase request in ViewBag
            ViewBag.PurchaseRequest = request;

            // Set layout depending on the role (ensure layout is set correctly)
            await SetLayoutData();

            // Pass the purchase request to the view
            return View(request);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessRequest(int purchaseRequestId, int selectedSupplierId)
        {
            // Fetch the purchase request by ID
            var request = await _context.PurchaseRequests.FindAsync(purchaseRequestId);
            if (request == null || request.Status != RequestStatus.Pending)
            {
                return NotFound(); // Ensure the request exists and is pending
            }

            // Fetch the supplier by the selected SupplierId
            var supplier = await _context.Suppliers
                                         .Where(s => s.SupplierId == selectedSupplierId)
                                         .FirstOrDefaultAsync();

            if (supplier == null)
            {
                ModelState.AddModelError("", "The selected supplier is not valid.");

                // Repopulate the suppliers dropdown and return the view with the error
                var suppliers = await _context.Suppliers
                                              .Select(s => new
                                              {
                                                  s.SupplierId,
                                                  s.SupplierName
                                              })
                                              .ToListAsync();
                ViewBag.Suppliers = new SelectList(suppliers, "SupplierId", "SupplierName");

                ViewBag.PurchaseRequest = request; // Keep the purchase request data
                return View(request);
            }

            // Update the request to assign the supplier
            request.SupplierId = supplier.SupplierId; // Correctly use SupplierId from Suppliers table
            request.Status = RequestStatus.Approved; // Mark as approved or another status

            // Create a new RFQ
            var rfq = new RFQ
            {
                PurchaseRequestId = purchaseRequestId,
                SupplierId = supplier.SupplierId, // Use correct SupplierId
                Status = "Processed", // Default status for RFQ
                CreatedDate = DateTime.Now
            };

            // Add the RFQ to the context
            _context.RFQs.Add(rfq);

            // Save changes to the database
            await _context.SaveChangesAsync();

            // Redirect to the RFQ index or another appropriate page
            return RedirectToAction("ViewUnassignedRequests");
        }
    }
}
