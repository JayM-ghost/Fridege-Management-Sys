using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Services.UserAccountMapping;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Data.Notifications;
using Ont3010_Project_YA2024.Models.Purchasing_manager;
using System.Security.Claims;

namespace Ont3010_Project_YA2024.Controllers.Purchasing_Manager
{
    public class PurchaseOrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchaseOrderController(ApplicationDbContext context,BusinessService businessService)
        {
            _context = context;
        }
        // GET: PurchaseOrder/Index
        public async Task<IActionResult> Index()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Set the layout based on the user role
            ViewData["Layout"] = userRole switch
            {
                "Purchasing Manager" => "~/Views/Shared/_PurchasingManagerLayout.cshtml",
                "Supplier" => "~/Views/Shared/_SupplierLayout.cshtml",
                _ => "~/Views/Shared/_Layout.cshtml" // Default layout
            };

            var purchaseOrders = await _context.PurchaseOrders.ToListAsync();
            return View(purchaseOrders);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: PurchaseOrder/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrder purchaseOrder)
        {
            if (!ModelState.IsValid)
            {
                _context.PurchaseOrders.Add(purchaseOrder);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(purchaseOrder);
        }
        // GET: PurchaseOrder/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            ViewData["Layout"] = userRole switch
            {
                "Purchasing Manager" => "~/Views/Shared/_PurchasingManagerLayout.cshtml",
                "Supplier" => "~/Views/Shared/_SupplierLayout.cshtml"
             
            };
            var purchaseOrder = await _context.PurchaseOrders
                .FirstOrDefaultAsync(m => m.PurchaseOrderId == id);

            if (purchaseOrder == null)
            {
                return NotFound();
            }

            return View(purchaseOrder);
        }

        // GET: PurchaseOrder/Delete/5
        // GET: PurchaseOrder/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchaseOrder = await _context.PurchaseOrders
                .FirstOrDefaultAsync(m => m.PurchaseOrderId == id);

            if (purchaseOrder == null)
            {
                return NotFound();
            }

            return View(purchaseOrder);
        }

        // POST: PurchaseOrder/DeleteConfirmed
    
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);

            if (purchaseOrder == null)
            {
                // Log an error message for debugging
                ModelState.AddModelError("", "Purchase Order not found.");
                return RedirectToAction(nameof(Index)); // Redirect if not found
            }

            _context.PurchaseOrders.Remove(purchaseOrder);
            await _context.SaveChangesAsync(); // Save changes to database

            // Optionally log the deletion
            Console.WriteLine($"Purchase Order with ID {id} deleted successfully.");

            return RedirectToAction(nameof(Index)); // Redirect to Index after deletion
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
            if (purchaseOrder == null)
            {
                return NotFound();
            }
            return View(purchaseOrder);
        }

        // POST: PurchaseOrder/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PurchaseOrderId,QuotationNumber,SupplierName,Address,ContactNumber,ItemDescription,QuotedPrice,DateCreated")] PurchaseOrder purchaseOrder)
        {
            if (id != purchaseOrder.PurchaseOrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(purchaseOrder);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PurchaseOrderExists(purchaseOrder.PurchaseOrderId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(purchaseOrder);
        }

        private bool PurchaseOrderExists(int id)
        {
            return _context.PurchaseOrders.Any(e => e.PurchaseOrderId == id);
        }
    }
}
