using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.CustomerLiaison;
using Ont3010_Project_YA2024.Models.InventoryLiaison;

namespace Ont3010_Project_YA2024.Controllers.CustomerLiaison
{
    [Authorize(Roles = "Customer Liaison")]
    public class FridgeAllocationController : BaseController
    {

        private readonly ApplicationDbContext _context;

        public FridgeAllocationController(BusinessService businessService,ApplicationDbContext context)
             : base(businessService, context)
        {
            _context = context;
        }

        // GET: FridgeAllocation/Create
        public async Task<IActionResult> Create()
        {
            // Fetch customers and fridges from the database
            var customers = await _context.Customers
                .Where(c => !c.IsDeleted && !_context.FridgeAllocations.Any(fa => fa.CustomerId == c.CustomerId))
                .ToListAsync();

            // Filter fridges that are not scrapped, not deleted, not allocated, and in stock
            var fridges = await _context.Fridges
                .Where(f => !f.IsScrapped && !f.IsDeleted && !f.IsAllocated && f.IsInStock)
                .ToListAsync();

            // Create SelectLists for the dropdowns
            ViewBag.CustomerId = new SelectList(customers, "CustomerId", "FirstName");
            ViewBag.FridgeId = new SelectList(fridges, "FridgeId", "ModelType");

            await SetLayoutData();
            return View();
        }


        // POST: FridgeAllocation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FridgeAllocation fridgeAllocation)
        {
            if (!ModelState.IsValid)
            {
                var fridge = await _context.Fridges.FindAsync(fridgeAllocation.FridgeId);
                if (fridge == null || fridge.IsScrapped)
                {
                    // Add error message if fridge is scrapped or not found
                    ModelState.AddModelError("", "Fridge is either scrapped or does not exist.");
                }
                else
                {
                    // Set the AllocationDate to the current date and add the allocation to the context
                    fridgeAllocation.AllocationDate = DateTime.Now;
                    fridgeAllocation.IsProcessed = false; // Ensure that IsProcessed is false
                    fridgeAllocation.CreatedDate = DateTime.Now;
                    fridgeAllocation.CreatedBy = User.Identity.Name;

                    _context.FridgeAllocations.Add(fridgeAllocation);

                    // Mark the fridge as allocated
                    fridge.IsAllocated = true;
                    _context.Fridges.Update(fridge);

                    await _context.SaveChangesAsync();
                    TempData["created"] = "Fridge Allocation created successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Repopulate the dropdowns if the model state is invalid
            ViewData["CustomerId"] = new SelectList(await _context.Customers.ToListAsync(), "CustomerId", "FirstName", fridgeAllocation.CustomerId);
            ViewData["FridgeId"] = new SelectList(await _context.Fridges.Where(f => !f.IsScrapped).ToListAsync(), "FridgeId", "ModelType", fridgeAllocation.FridgeId);
            await SetLayoutData();
            return View(fridgeAllocation);
        }

        // GET: FridgeAllocation/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.FridgeAllocations == null)
            {
                return NotFound();
            }

            var fridgeAllocation = await _context.FridgeAllocations
                .Include(f => f.Customer)
                .Include(f => f.Fridge)
                 .Include(f => f.ProcessAllocations)
                .FirstOrDefaultAsync(m => m.FridgeAllocationId == id);
            if (fridgeAllocation == null)
            {
                return NotFound();
            }
            await SetLayoutData();
            return View(fridgeAllocation);
        }

        // GET: FridgeAllocation/Index
        public async Task<IActionResult> Index()
        {
            await SetLayoutData();
            var allocations = _context.FridgeAllocations
                .Include(f => f.Customer)
                .Include(f => f.Fridge);

            return View(await allocations.ToListAsync());
        }
    }
}
