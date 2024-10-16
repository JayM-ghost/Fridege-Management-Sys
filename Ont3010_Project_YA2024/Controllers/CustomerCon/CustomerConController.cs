using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Models.CustomerLiaison;
using System.Security.Claims;

namespace Ont3010_Project_YA2024.Controllers.CustomerCon
{
    [Authorize(Roles = "Customer")]
    public class CustomerConController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CustomerConController> _logger;
        private readonly UserManager<IdentityUser> _userManager;

        public CustomerConController(
            BusinessService businessService,
            ApplicationDbContext context,
            ILogger<CustomerConController> logger,
            UserManager<IdentityUser> userManager)
            : base(businessService, context)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await SetLayoutData(); // Make sure layout data is set
            return View(); // Returns full view including layout
        }

        [HttpGet]
        public async Task<IActionResult> ViewAllocation()
        {
            // Get the currently logged-in user's email
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            // Retrieve the customer associated with the logged-in user's email
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.EmailAddress == userEmail);

            // Check if the customer exists
            if (customer == null)
            {
                ViewBag.Message = "Customer not found.";
                return View("NoAllocations"); // Redirect to a view that informs the user
            }

            // Retrieve all fridge allocations for this customer
            var fridgeAllocations = await _context.FridgeAllocations
                .Include(f => f.Fridge)
                .Include(f => f.ProcessAllocations)
                .Where(f => f.CustomerId == customer.CustomerId) // Use the CustomerId to filter allocations
                .ToListAsync();

            // Check if there are any allocations
            if (fridgeAllocations == null || !fridgeAllocations.Any())
            {
                ViewBag.Message = "You do not have any allocations associated with your account.";
                await SetLayoutData();
                return View("NoAllocations"); // Redirect to a view that informs the user
            }

            await SetLayoutData(); // Ensure layout data is set for the view

            // Return the list of fridge allocations to the view
            return View("FridgeAllocationsList", fridgeAllocations); // Pass the allocations to the view
        }

        [HttpGet]
        public async Task<IActionResult> ViewAllocationDetail(int id)
        {
            var allocation = await _context.FridgeAllocations
                .Include(f => f.Fridge)
                .Include(f => f.ProcessAllocations)
                .FirstOrDefaultAsync(a => a.FridgeAllocationId == id);

            if (allocation == null)
            {
                return NotFound(); // Handle not found scenario
            }
            await SetLayoutData();
            return View(allocation); // Return the view with the allocation details
        }

    }
}
