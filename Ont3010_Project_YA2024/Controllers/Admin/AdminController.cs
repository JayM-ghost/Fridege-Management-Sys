using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;

[Authorize(Roles = "Administrator")]
public class AdminController : BaseController
{
    private readonly ILogger<AdminController> _logger;
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(BusinessService businessService, ApplicationDbContext context, ILogger<AdminController> logger, UserManager<IdentityUser> userManager)
        : base(businessService, context) // Ensure these parameters match the BaseController constructor
    {
        _logger = logger;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        await SetLayoutData(); // Use the shared method from BaseController

        // Get the UserID from the current user
        var userId = _userManager.GetUserId(User);

        // Fetch the user from the UserManager
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            // Handle the case where the user is not found
            return NotFound();
        }

        // Retrieve FirstName and LastName properties from Employee model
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
