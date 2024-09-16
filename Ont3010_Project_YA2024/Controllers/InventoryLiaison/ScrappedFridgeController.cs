using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.InventoryLiaison;

namespace Ont3010_Project_YA2024.Controllers.InventoryLiaison
{
    [Authorize(Roles = "Inventory Liaison")]
    public class ScrappedFridgeController : BaseController
    {

        private readonly ApplicationDbContext _context;

        public ScrappedFridgeController(BusinessService businessService ,ApplicationDbContext context)
             : base(businessService, context)
        {
            _context = context;
        }

        // GET: ScrappedFridge
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await SetLayoutData();
            var scrappedFridges = _context.ScrappedFridges.Include(s => s.Fridge);
            return View(await scrappedFridges.ToListAsync());
        }

        // GET: ScrappedFridge/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["FridgeId"] = new SelectList(_context.Fridges.Where(f => !f.IsScrapped), "FridgeId", "SerialNumber");
            await SetLayoutData();
            return View();
        }

        // POST: ScrappedFridge/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ScrappedFridge scrappedFridge)
        {
            if (!ModelState.IsValid)
            {
                // Check only by FridgeId
                var fridge = await _context.Fridges
                    .SingleOrDefaultAsync(f => f.FridgeId == scrappedFridge.FridgeId);

                if (fridge != null)
                {
                    // Update the Fridge to indicate it's scrapped
                    fridge.IsScrapped = true;
                    _context.Update(fridge);

                    scrappedFridge.CreatedBy = User.Identity.Name;
                    scrappedFridge.CreatedDate = DateTime.Now;
                    scrappedFridge.ScrapDate = DateTime.Now;
                    _context.ScrappedFridges.Add(scrappedFridge);

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Fridge not found.");
            }

            ViewData["FridgeId"] = new SelectList(_context.Fridges.Where(f => !f.IsScrapped), "FridgeId", "SerialNumber", scrappedFridge.FridgeId);
            return View(scrappedFridge);
        }

    }
}
