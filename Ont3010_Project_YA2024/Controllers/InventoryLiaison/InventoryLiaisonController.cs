using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Controllers.CustomerLiaison;
using Ont3010_Project_YA2024.Data;

namespace Ont3010_Project_YA2024.Controllers.InventoryLiaison
{
    [Authorize(Roles = "Inventory Liaison")]
    public class InventoryLiaisonController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InventoryLiaisonController> _logger;
        private readonly UserManager<IdentityUser> _userManager;

        public InventoryLiaisonController(BusinessService businessService ,ApplicationDbContext context, ILogger<InventoryLiaisonController> logger, UserManager<IdentityUser> userManager)
             : base(businessService, context)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            await SetLayoutData();
            // Get the UserID from the current user
            var userId = _userManager.GetUserId(User);

            // Fetch the user from the UserManager
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                // Handle the case where the user is not found
                return NotFound();
            }

            // Retrieve FirstName and LastName properties from Employee model (you need to fetch the Employee entity from the database)
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);

            if (employee == null)
            {
                // Handle the case where the employee is not found
                return NotFound();
            }

            // Pass the FirstName and LastName to the ViewData dictionary
            ViewData["FirstName"] = employee.FirstName;
            ViewData["LastName"] = employee.LastName;

            return View();
        }
    }
}