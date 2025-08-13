using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Controllers.Purchasing_Manager;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Data.Notifications;
using Ont3010_Project_YA2024.Models.Purchasing_manager;
using System.Collections.Generic;
using System.Security.Claims;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace Ont3010_Project_YA2024.Controllers.PurchasingManager
{
    public class RFQController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly Microsoft.AspNetCore.Identity.UserManager<IdentityUser> _userManager;

        public RFQController(BusinessService businessService, ApplicationDbContext context
            , ILogger<IdentityUser> logger, Microsoft.AspNetCore.Identity.UserManager<IdentityUser> userManager, INotificationService notificationService)
            : base(businessService, context, notificationService)
        {
            _context = context;
            _userManager = userManager;
        }

        // View RFQs for logged-in supplier
        public async Task<IActionResult> Index()
        {
            var username = User.Identity.Name;

            var supplier = await _context.Suppliers
                                          .FirstOrDefaultAsync(s => s.EmailAddress == username); // or s.Username

            if (supplier == null)
            {
                return NotFound();
            }

            // Fetch RFQs for the logged-in supplier that are not quoted
            var rfqs = await _context.RFQs
                                     .Where(r => r.SupplierId == supplier.SupplierId && r.Status != "Quoted") // Exclude quoted RFQs
                                     .ToListAsync();

            await SetLayoutData();
            return View(rfqs);
        }

        // GET for RFQ processing
        [HttpGet("RFQ/ProcessRFQ/{id}")]
        public IActionResult ProcessRFQ(int id)
        {
            var rfq = _context.RFQs
                .Include(r => r.PurchaseRequest)
                .Include(r => r.Supplier)
                .FirstOrDefault(r => r.RFQId == id);

            if (rfq == null)
            {
                return NotFound();
            }

            return View(rfq);
        }


        // POST for RFQ processing  
        // POST for RFQ processing  
        [HttpPost("RFQ/ProcessRFQConfirmed/{rfqId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessRFQConfirmed(int rfqId, int supplierId, decimal price)
        {
            var rfq = await _context.RFQs.FindAsync(rfqId);
            if (rfq == null)
            {
                return NotFound();
            }

            // Price validation
            if (price <= 0)
            {
                ModelState.AddModelError("", "Price must be a positive value.");
                await SetLayoutData();
                return View(rfq); // Ensure there's a view for this action
            }

            try
            {
                // Update RFQ's Price and Status
                rfq.Price = price; // Update price
                rfq.Status = "Quoted"; // Update status

                // Save changes to RFQ
                _context.RFQs.Update(rfq);
                await _context.SaveChangesAsync();

                // Create new Quotation
                var quotation = new Quotation
                {
                    RFQId = rfqId,
                    SupplierId = supplierId,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now,
                    UpdatedBy = User?.Identity?.Name ?? "System" // Fallback if user is not logged in
                };

                _context.Quotations.Add(quotation);
                await _context.SaveChangesAsync();

                // Redirect to Index after successful processing
                return RedirectToAction("Index");
            }
            catch (DbUpdateException dbEx)
            {
                // Consider logging the error
                ModelState.AddModelError("", "An error occurred while saving to the database. " + dbEx.Message);
                return View(rfq);
            }
            catch (Exception ex)
            {
                // Consider logging the error
                ModelState.AddModelError("", "An error occurred while processing the RFQ. " + ex.Message);
                await SetLayoutData();
                return View(rfq);
            }
        }




        // Details view for a specific RFQ
        public async Task<IActionResult> Details(int id)
        {
            var rfq = await _context.RFQs
                                    .Include(r => r.PurchaseRequest)
                                    .Include(r => r.Supplier)
                                    .FirstOrDefaultAsync(r => r.RFQId == id);

            if (rfq == null)
            {
                return NotFound();
            }

            return View(rfq);
        }
    }
}
