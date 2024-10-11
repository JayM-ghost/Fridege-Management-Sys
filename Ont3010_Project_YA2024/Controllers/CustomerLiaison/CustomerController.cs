using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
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
        private readonly Microsoft.AspNetCore.Identity.UserManager<IdentityUser> _userManager;

        public CustomerController(BusinessService businessService, ApplicationDbContext context, Microsoft.AspNetCore.Identity.UserManager<IdentityUser> userManager)
             : base(businessService, context)
        {
            _context = context;
            _userManager = userManager;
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

        public async Task<IActionResult> Index(string searchString, string sortOrder, string sortDirection, int page = 1)
        {
            SetLayoutBasedOnRole();
            await SetLayoutData();

            // Set default values if null or empty
            sortDirection = string.IsNullOrEmpty(sortDirection) ? "asc" : sortDirection;
            sortOrder = string.IsNullOrEmpty(sortOrder) ? "FirstName" : sortOrder;

            // Set ViewData for sort and search states
            ViewData["CurrentSort"] = sortOrder;
            ViewData["CurrentDirection"] = sortDirection;
            ViewData["CurrentFilter"] = searchString;

            // Initialize the customer query
            var customers = _context.Customers
           .Include(c => c.FridgeAllocations)  // Include FridgeAllocations
           .Include(c => c.ProcessAllocations)  // Include ProcessAllocations
           .AsQueryable();

            // Apply search functionality
            if (!string.IsNullOrEmpty(searchString))
            {
                var searchTerms = searchString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                customers = customers.Where(c =>
                    c.FirstName.Contains(searchString) ||
                    c.LastName.Contains(searchString) ||
                    (searchTerms.Length > 1 &&
                     searchTerms.Any(term => c.FirstName.Contains(term)) &&
                     searchTerms.Any(term => c.LastName.Contains(term)))
                );
            }

            // Apply sorting
            customers = SortCustomers(customers, sortOrder, sortDirection);

            // Pagination logic
            int pageSize = 10;
            var totalCustomers = await customers.CountAsync();
            var pagedList = await customers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Pass total pages and current page to the view
            ViewBag.TotalPages = (int)Math.Ceiling(totalCustomers / (double)pageSize);
            ViewBag.CurrentPage = page;

            // Return the paged, sorted, and filtered list of customers
            return View(pagedList);
        }

        private IQueryable<Customer> SortCustomers(IQueryable<Customer> customers, string sortOrder, string sortDirection)
        {
            var isAscending = sortDirection.ToLower() == "asc";

            // Apply sorting based on the sortOrder and sortDirection parameters
            return sortOrder.ToLower() switch
            {
                "firstname" => isAscending ? customers.OrderBy(c => c.FirstName) : customers.OrderByDescending(c => c.FirstName),
                "lastname" => isAscending ? customers.OrderBy(c => c.LastName) : customers.OrderByDescending(c => c.LastName),
                "emailaddress" => isAscending ? customers.OrderBy(c => c.EmailAddress) : customers.OrderByDescending(c => c.EmailAddress),
                "companyname" => isAscending ? customers.OrderBy(c => c.BusinessName) : customers.OrderByDescending(c => c.BusinessName),
                _ => isAscending ? customers.OrderBy(c => c.FirstName) : customers.OrderByDescending(c => c.FirstName),
            };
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
                if (EmailExists(customer.EmailAddress))
                {
                    TempData["Error"] = "A customer with this email already exists.";
                    SetLayoutBasedOnRole();
                    await SetLayoutData();
                    return View(customer);
                }

                var generatedPassword = GenerateRandomPassword();

                // Create new customer object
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

                // Add the customer to the database
                _context.Customers.Add(newCustomer);
                await _context.SaveChangesAsync();

                // Assign the customer to the "Customer" role using UserManager
                var identityUser = new IdentityUser
                {
                    UserName = customer.EmailAddress,
                    Email = customer.EmailAddress
                };

                // Create user in Identity system with generated password
                var createUserResult = await _userManager.CreateAsync(identityUser, generatedPassword);
                if (createUserResult.Succeeded)
                {
                    // Confirm the user's email automatically to avoid the "account is not active" issue
                    var emailConfirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(identityUser);
                    await _userManager.ConfirmEmailAsync(identityUser, emailConfirmationToken);

                    // Assign the "Customer" role to the new user
                    var addRoleResult = await _userManager.AddToRoleAsync(identityUser, "Customer");

                    if (addRoleResult.Succeeded)
                    {
                        TempData["created"] = "Customer created and role assigned successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["Error"] = "Customer created, but there was an issue assigning the role.";
                    }
                }
                else
                {
                    TempData["Error"] = "There was an issue creating the user in the system.";
                }
            }
            catch (DbUpdateException dbEx)
            {
                TempData["Error"] = $"A database error occurred while creating the customer: {dbEx.Message}";
                if (dbEx.InnerException != null)
                {
                    TempData["Error"] += $" Inner exception: {dbEx.InnerException.Message}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An unexpected error occurred while creating the customer: {ex.Message}";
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

            var customer = await _context.Customers
                .Include(c => c.FridgeAllocations)  // Include FridgeAllocations
                .Include(c => c.ProcessAllocations) // Include ProcessAllocations
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.CustomerId == id);

            if (customer == null)
            {
                return NotFound("Customer not found.");
            }

            // Normalize the CreatedBy email for the Customer entity
            if (!string.IsNullOrEmpty(customer.CreatedBy))
            {
                string normalizedEmail = customer.CreatedBy.Trim().ToLower();
                var user = await _userManager.FindByEmailAsync(normalizedEmail);

                if (user != null)
                {
                    var employee = await _context.Employees
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e => e.Email == normalizedEmail && !e.IsDeleted);
                    if (employee != null)
                    {
                        customer.CreatedBy = $"{employee.FirstName} {employee.LastName}";
                    }
                }
            }

            // Fetch user details for FridgeAllocations
            foreach (var fridgeAllocation in customer.FridgeAllocations)
            {
                if (!string.IsNullOrEmpty(fridgeAllocation.CreatedBy))
                {
                    // Normalize the CreatedBy email
                    string normalizedEmail = fridgeAllocation.CreatedBy.Trim().ToLower();

                    var employee = await _context.Employees
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e => e.Email.Trim().ToLower() == normalizedEmail && !e.IsDeleted);
                    if (employee != null)
                    {
                        fridgeAllocation.CreatedBy = $"{employee.FirstName} {employee.LastName}";
                    }
                }
            }


            foreach (var processAllocation in customer.ProcessAllocations)
            {
                if (!string.IsNullOrEmpty(processAllocation.LastModifiedBy))
                {
                    // Normalize the LastModifiedBy email
                    string normalizedEmail = processAllocation.LastModifiedBy.Trim().ToLower();

                    // Fetch the employee based on the normalized email
                    var employee = await _context.Employees
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e => e.Email.Trim().ToLower() == normalizedEmail && !e.IsDeleted);

                    // If the employee is found, replace the email with their full name
                    if (employee != null)
                    {
                        processAllocation.LastModifiedBy = $"{employee.FirstName} {employee.LastName}";
                    }
                    else
                    {
                        // Optionally, handle cases where the employee is not found
                        processAllocation.LastModifiedBy = "Unknown User";
                       
                    }
                }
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

                if (EmailExists(customer.EmailAddress, id))
                {
                    TempData["Error"] = "A customer with this email already exists.";
                    SetLayoutBasedOnRole();
                    await SetLayoutData();
                    return View(customer);
                }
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
                customer.IsDeleted = true;
                _context.Customers.Update(customer);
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

        [HttpPost, ActionName("Restore")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null || !customer.IsDeleted)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Set IsDeleted to false to restore the customer
                customer.IsDeleted = false;
                _context.Customers.Update(customer); // Update the customer
                await _context.SaveChangesAsync();
                TempData["restored"] = "Customer restored successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Something went wrong while restoring the customer.";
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
        private bool EmailExists(string email, int? customerId = null)
        {
            if (customerId == null)
            {
                return _context.Customers.Any(c => c.EmailAddress == email);
            }
            return _context.Customers.Any(c => c.EmailAddress == email && c.CustomerId != customerId);
        }


    }
}
