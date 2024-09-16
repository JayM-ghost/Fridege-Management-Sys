using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.InventoryLiaison;

namespace Ont3010_Project_YA2024.Controllers.InventoryLiaison
{
    [Authorize(Roles = "Inventory Liaison")]
    public class PurchaseRequestController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public PurchaseRequestController(BusinessService businessService,ApplicationDbContext context)
             : base(businessService, context)
        {
            _context = context;
        }

        // GET: PurchaseRequest
        public async Task<IActionResult> Index()
        {
            await SetLayoutData();
            var purchaseRequests = await _context.PurchaseRequests
                .Include(p => p.Fridge) // Include the Fridge navigation property
                .ToListAsync();
            return View(purchaseRequests);
        }

        // GET: PurchaseRequest/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            await SetLayoutData();
            var purchaseRequest = await _context.PurchaseRequests
                .Include(p => p.Fridge) // Include the Fridge navigation property
                .FirstOrDefaultAsync(m => m.PurchaseRequestId == id);
            if (purchaseRequest == null)
            {
                return NotFound();
            }

            return View(purchaseRequest);
        }

        // GET: PurchaseRequest/Create
        public async Task <IActionResult> Create()
        {
            ViewData["FridgeId"] = new SelectList(_context.Fridges.Where(f => f.IsInStock), "FridgeId", "ModelType");
            await SetLayoutData();
            return View();
        }

        // POST: PurchaseRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseRequest purchaseRequest)
        {
            if (!ModelState.IsValid)
            {
                purchaseRequest.CreatedBy = User.Identity.Name;
                purchaseRequest.CreatedDate = DateTime.Now;
                _context.Add(purchaseRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FridgeId"] = new SelectList(_context.Fridges.Where(f => f.IsInStock), "FridgeId", "ModelType", purchaseRequest.FridgeId);
            await SetLayoutData();
            return View(purchaseRequest);
        }

       
        private bool PurchaseRequestExists(int id)
        {
            return _context.PurchaseRequests.Any(e => e.PurchaseRequestId == id);
        }
    }
}
