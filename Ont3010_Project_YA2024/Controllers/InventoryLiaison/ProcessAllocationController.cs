using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.InventoryLiaison;

namespace Ont3010_Project_YA2024.Controllers.InventoryLiaison
{
    [Authorize(Roles = "Inventory Liaison")]
    public class ProcessAllocationController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public ProcessAllocationController(BusinessService businessService,ApplicationDbContext context)
             : base(businessService, context)
        {
            _context = context;
        }

        // GET: ProcessAllocation/Index
        public async Task<IActionResult> Index()
        {
          
            var allocations = _context.FridgeAllocations
                .Include(fa => fa.Customer)
                .Include(fa => fa.Fridge)
                .Where(fa => !fa.IsProcessed) // Show only unprocessed allocations
                .Select(fa => new ProcessAllocation
                {
                    ProcessAllocationId = fa.FridgeAllocationId, // Unique ID for ProcessAllocation
                    FridgeAllocationId = fa.FridgeAllocationId,
                    CustomerName = fa.Customer.LastName, // Assume you want LastName for display
                    FridgeId = fa.FridgeId,
                    DeliveryPickupDate = fa.AllocationDate,
                    SpecialInstructions = fa.SpecialInstructions,
                    ApprovalStatus = fa.IsProcessed ? "Processed" : "Not Processed",
                    ApprovalNote = "",  // No note at this stage
                    FridgeAllocation = fa
                })
                .OrderByDescending(pa => pa.DeliveryPickupDate); // Optional: Sort by DeliveryPickupDate
            await SetLayoutData();
            return View(await allocations.ToListAsync());
        }

        // GET: ProcessAllocation/Process/5
        public async Task<IActionResult> Process(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeAllocation = await _context.FridgeAllocations
                .Include(fa => fa.Customer)
                .Include(fa => fa.Fridge)
                .FirstOrDefaultAsync(m => m.FridgeAllocationId == id);
            if (fridgeAllocation == null)
            {
                return NotFound();
            }

            var model = new ProcessAllocation
            {
                ProcessAllocationId = fridgeAllocation.FridgeAllocationId,
                FridgeAllocationId = fridgeAllocation.FridgeAllocationId,
                CustomerName = fridgeAllocation.Customer.LastName,
                FridgeId = fridgeAllocation.FridgeId,
                DeliveryPickupDate = fridgeAllocation.AllocationDate,
                SpecialInstructions = fridgeAllocation.SpecialInstructions,
                ApprovalStatus = "",  // Default to empty; user will select status
                ApprovalNote = "",
                FridgeAllocation = fridgeAllocation
            };
            await SetLayoutData();
            return View(model);
        }

      [HttpPost, ActionName("Process")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ProcessConfirmed(int id, [Bind("FridgeAllocationId,ApprovalStatus,ApprovalNote")] ProcessAllocation processAllocation)
{
    if (id != processAllocation.FridgeAllocationId)
    {
        return NotFound();
    }

    var existingAllocation = await _context.FridgeAllocations
        .Include(fa => fa.Customer)
        .Include(fa => fa.Fridge)
        .FirstOrDefaultAsync(fa => fa.FridgeAllocationId == id);
        
    if (existingAllocation == null)
    {
        return NotFound();
    }

    // Ensure processAllocation is not null and its properties are valid
    if (processAllocation == null)
    {
        return BadRequest("ProcessAllocation cannot be null");
    }

    existingAllocation.IsProcessed = true;

    var newProcessAllocation = new ProcessAllocation
    {
        FridgeAllocationId = processAllocation.FridgeAllocationId,
        CustomerName = existingAllocation.Customer?.LastName ?? "Unknown", // Handle potential null
        FridgeId = existingAllocation.FridgeId,
        DeliveryPickupDate = existingAllocation.AllocationDate,
        SpecialInstructions = existingAllocation.SpecialInstructions,
        ApprovalStatus = processAllocation.ApprovalStatus,
        ApprovalNote = processAllocation.ApprovalNote,
        LastModifiedBy = User.Identity.Name,
        LastModifiedDate = DateTime.Now,
        FridgeAllocation = existingAllocation
    };

    _context.ProcessAllocations.Add(newProcessAllocation);
    _context.FridgeAllocations.Update(existingAllocation);

    await SetLayoutData();
    await _context.SaveChangesAsync();

    TempData["processed"] = "Fridge Allocation processed successfully!";
    return RedirectToAction(nameof(Index));
}


        // GET: ProcessAllocation/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var processAllocation = await _context.ProcessAllocations
                .Include(pa => pa.FridgeAllocation)
                .ThenInclude(fa => fa.Customer)
                .Include(pa => pa.FridgeAllocation)
                .ThenInclude(fa => fa.Fridge)
                .FirstOrDefaultAsync(m => m.ProcessAllocationId == id);
            if (processAllocation == null)
            {
                return NotFound();
            }
            await SetLayoutData();
            return View(processAllocation);
        }

        // Check if ProcessAllocation record exists
        private bool ProcessAllocationExists(int id)
        {
            return _context.ProcessAllocations.Any(e => e.ProcessAllocationId == id);
        }
    }
}