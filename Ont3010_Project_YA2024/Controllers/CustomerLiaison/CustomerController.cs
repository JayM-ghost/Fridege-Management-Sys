using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.admin;
using Ont3010_Project_YA2024.Models.CustomerLiaison;
using System.Text;
using System.Threading.Tasks;

namespace Ont3010_Project_YA2024.Controllers.Admin
{
    [Authorize(Roles = "Administrator, Customer Liaison")]
    public class CustomerController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(BusinessService businessService, ApplicationDbContext context)
             : base(businessService, context)
        {
            _context = context;
        }

        private void SetLayoutBasedOnRole()
        {
            if (User.IsInRole("Administrator"))
            {
                ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
            }
            else if (User.IsInRole("Customer Liaison"))
            {
                ViewData["Layout"] = "~/Views/Shared/_CustomerLiaisonLayout.cshtml";
            }
            else
            {
                ViewData["Layout"] = "~/Views/Shared/_Layout.cshtml";
            }
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customers.ToListAsync();
            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view
            return View(customers);
        }

        public async Task<IActionResult> Create()
        {
            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                SetLayoutBasedOnRole();
                await SetLayoutData(); // Ensure layout data is set before rendering the view with validation errors
                return View(customer);
            }

            try
            {
                var generatedPassword = GenerateRandomPassword();

                var newCustomer = new Customer
                {
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    Title = customer.Title, // Include title if necessary
                    EmailAddress = customer.EmailAddress,
                    PhoneNumber = customer.PhoneNumber,
                    BusinessRole = customer.BusinessRole ?? "Unknown Role", // Optional fallback
                    BusinessName = customer.BusinessName,
                    BusinessEmailAddress = customer.BusinessEmailAddress,
                    BusinessPhoneNumber = customer.BusinessPhoneNumber,
                    BusinessType = customer.BusinessType ?? "Unknown", // Handle optional fields with defaults
                    Industry = customer.Industry ?? "Unspecified",
                    StreetAddress = customer.StreetAddress,
                    City = customer.City,
                    PostalCode = customer.PostalCode,
                    Province = customer.Province,
                    Country = customer.Country,
                    Password = generatedPassword, // Hash the password for security
                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity?.Name ?? "System", // Fallback to "System" if no user is logged in
                    IsDeleted = false
                };


                _context.Customers.Add(newCustomer);
                await _context.SaveChangesAsync();

                TempData["created"] = "Customer created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException dbEx)
            {
                TempData["Error"] = $"A database error occurred while creating the customer: {dbEx.Message}";
                // Log the detailed error (dbEx) for further analysis
                if (dbEx.InnerException != null)
                {
                    TempData["Error"] += $" Inner exception: {dbEx.InnerException.Message}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An unexpected error occurred while creating the customer: {ex.Message}";
                // Log the detailed error (ex) for further analysis
            }

            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view with errors
            return View(customer);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound("Customer ID is not provided.");
            }

            var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound("Customer not found.");
            }

            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view
            return View(customer);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound("Customer ID is not provided.");
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(e => e.CustomerId == id);
            if (customer == null)
            {
                return NotFound("Customer not found.");
            }

            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return NotFound("Customer ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    customer.ModifiedBy = User.Identity.Name;
                    customer.ModifiedDate = DateTime.Now;

                    _context.Customers.Update(customer);
                    await _context.SaveChangesAsync();
                    TempData["updated"] = "Customer updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
                    {
                        return NotFound("Customer not found.");
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view with validation errors
            return View(customer);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Customers == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view
            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
                TempData["deleted"] = "Customer deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Something went wrong while deleting the customer.";
            }

            SetLayoutBasedOnRole();
            await SetLayoutData(); // Ensure layout data is set before rendering the view with errors
            return View(customer);
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }

        private string GenerateRandomPassword()
        {
            const int passwordLength = 12;
            const string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_-";
            StringBuilder password = new StringBuilder();
            Random random = new Random();

            while (password.Length < passwordLength)
            {
                password.Append(validChars[random.Next(validChars.Length)]);
            }

            return password.ToString();
        }

    }
}
