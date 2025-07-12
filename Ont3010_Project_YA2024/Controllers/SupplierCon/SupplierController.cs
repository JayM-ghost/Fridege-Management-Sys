using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ont3010_Project_YA2024.Controllers.Maintenance_Technician;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Data.Notifications;
using Ont3010_Project_YA2024.Data;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Models.Purchasing_manager;
using Ont3010_Project_YA2024.Models.CustomerLiaison;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualStudio.Services.Notification;

namespace Ont3010_Project_YA2024.Controllers.Supplier
{
    public class SupplierController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MaintenanceTechnicianController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        public SupplierController(BusinessService businessService, ApplicationDbContext context
            , ILogger<MaintenanceTechnicianController> logger, UserManager<IdentityUser> userManager, INotificationService notificationService)
            : base(businessService, context, notificationService)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }
        public async Task<IActionResult> List()
        {
            await SetLayoutData();
            return View(await _context.Suppliers.ToListAsync());
        }
        public async Task<IActionResult> Index()
        {
            await SetLayoutData();
            return View();
        }

        // GET: Suppliers/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetLayoutData();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierD supplier)
        {
            if (ModelState.IsValid)
            {
                // Set layout and render view in case of validation errors
               
                await SetLayoutData();
                await EmployeeNotification();
                return View(supplier);
            }

            try 
            {
                if (EmailAddressExists(supplier.EmailAddress))
                {
                    TempData["Error"] = "A supplier with this email already exists.";
                   
                    await SetLayoutData();
                    return View(supplier);
                }

                // Generate a random password
                var generatedPassword = GenerateRandomPassword();
                var setting = await _businessService.GetSettingAsync();
                var businessName = setting?.BusinessName ?? "Default Company Name";

                var newSupplier = new SupplierD 
                {
                    SupplierName = supplier.SupplierName,
                    PhoneNumber = supplier.PhoneNumber,
                    EmailAddress = supplier.EmailAddress,
                    LegalStatus = supplier.LegalStatus,
                    StreetAddress = supplier.StreetAddress,
                    City = supplier.City,
                    Code = supplier.Code,
                    Province = supplier.Province,
                    Country = supplier.Country ?? "Unknown",
                    FirstName = supplier.FirstName ?? "Unspecified",
                    LastName = supplier.LastName,
                    Title = supplier.Title,
                    AlternnativePhoneNumber = supplier.AlternnativePhoneNumber,
                    BusinessRole = supplier.BusinessRole,
                    Password = generatedPassword,
                    CreatedBy = User.Identity.Name

                };

                int? employeeId = null; // Initialize to null
                if (!string.IsNullOrEmpty(supplier.CreatedBy))
                {
                    string normalizedEmail = supplier.CreatedBy.Trim().ToLower();
                    var user = await _userManager.FindByEmailAsync(normalizedEmail);

                    if (user != null)
                    {
                        // Fetch the Employee ID
                        var employee = await _context.Employees
                            .AsNoTracking()
                            .FirstOrDefaultAsync(e => e.Email == normalizedEmail && !e.IsDeleted);

                        if (employee != null)
                        {
                            employeeId = employee.EmployeeId; // Get the Employee ID
                        }
                    }
                }

                // Add customer to the database
                _context.Suppliers.Add(newSupplier);
                await _context.SaveChangesAsync();
                //if (employeeId.HasValue)
                //{
                //    //var notification = new Notification
                //    //{
                //    //    Message = $"New customer added: {newSupplier.SupplierName},
                //    //    ActionBy = User.Identity?.Name ?? "System",
                //    //    EmployeeId = employeeId.Value, // Set the retrieved Employee ID
                //    //    CustomerId = newCustomer.CustomerId, // Assuming you have a way to set this
                //    //    Date = DateTime.Now,
                //    //    IsRead = false
                //    //};

                //    // Add the notification to the context and save
                //    _context.Notifications.Add(notification);
                //    await _context.SaveChangesAsync();
                //}
                // Assign user in Identity system
                var identityUser = new IdentityUser
                {
                    UserName = supplier.EmailAddress,
                    Email = supplier.EmailAddress
                };
                // Create user in Identity system with generated password
                var createUserResult = await _userManager.CreateAsync(identityUser, generatedPassword);
                if (createUserResult.Succeeded)
                {
                    // Confirm the user's email
                    var emailConfirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(identityUser);
                    await _userManager.ConfirmEmailAsync(identityUser, emailConfirmationToken);

                    // Assign "Customer" role
                    var addRoleResult = await _userManager.AddToRoleAsync(identityUser, "Supplier");
                }

                    await _context.SaveChangesAsync();
                return RedirectToAction(nameof(List));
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

            // Return view with errors if there are issues during the process
            
            await EmployeeNotification();
            await SetLayoutData();
            return View(supplier);
        }

        

        private bool EmailAddressExists(string emailAddress, int? supplierId = null)
        {
            if (supplierId == null)
            {
                return _context.Suppliers.Any(c => c.EmailAddress == emailAddress);
            }
            return _context.Suppliers.Any(c => c.EmailAddress == emailAddress && c.SupplierId != supplierId);
        }

        // GET: Suppliers/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s=> s.SupplierId==id);
            if (supplier == null)
            {
                return NotFound();
            }
            await SetLayoutData();
            return View(supplier);
        }

        // POST: Suppliers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SupplierD supplier)
        {
            // Check if the Supplier ID in the URL matches the Supplier ID in the form data
            if (id != supplier.SupplierId)
            {
                return NotFound("Supplier ID mismatch.");
            }
            // Retrieve the existing customer from the database
            var existingSupplier = await _context.Suppliers.FindAsync(id);
            if (existingSupplier == null)
            {
                return NotFound("Supplier not found.");
            }
            // Check if the model state is valid
            if (!ModelState.IsValid)

            { // Check for existing email
                if (EmailAddressExists(supplier.EmailAddress, id))
                {
                    TempData["Error"] = "A supplier with this email already exists.";
                   
                    await EmployeeNotification();
                    await SetLayoutData();
                    return View(supplier); // Return the view with validation errors
                }

                await SetLayoutData();
                return View(supplier);
            }

            try
            {
                existingSupplier.FirstName = supplier.FirstName;
                existingSupplier.LastName = supplier.LastName;
                existingSupplier.Title = supplier.Title;
                existingSupplier.EmailAddress = supplier.EmailAddress;
                existingSupplier.PhoneNumber = existingSupplier.PhoneNumber;
                existingSupplier.BusinessRole = supplier.BusinessRole;
                existingSupplier.StreetAddress = supplier.StreetAddress;
                existingSupplier.City = supplier.City;
                existingSupplier.Code = supplier.Code;
                existingSupplier.Province = supplier.Province;
                existingSupplier.Country = supplier.Country;
                existingSupplier.SupplierName = supplier.SupplierName;
                existingSupplier.Code = supplier.Code;
                existingSupplier.LegalStatus = supplier.LegalStatus;
                existingSupplier.AlternnativePhoneNumber = supplier.AlternnativePhoneNumber;

      
           
                // Update the supplier record in the database
                _context.Suppliers.Update(supplier);
                await _context.SaveChangesAsync();

                // Set a success message for display after redirect
                TempData["updated"] = "Supplier updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SupplierExists(supplier.SupplierId))
                {
                    return NotFound("Supplier not found.");
                }
                else
                {
                    throw;
                }
            }
        }
        // GET: Suppliers/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplier = await _context.Suppliers.AsNoTracking().FirstOrDefaultAsync(m => m.SupplierId == id);

            if (supplier == null)
            {
                return NotFound();
            }
            await SetLayoutData();
            return View(supplier);
        }

        // POST: Suppliers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Supplier has been deleted successfully!";
            }
            await SetLayoutData();
            return RedirectToAction(nameof(List));
        }
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(m => m.SupplierId == id);

            if (supplier == null)
            {
                return NotFound();
            }

            return View(supplier);
        }

        // Check if the Supplier exists
        private bool SupplierExists(int id)
        {
            return _context.Suppliers.Any(e => e.SupplierId == id);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessRFQ(int rfqId, decimal price)
        {
            var rfq = await _context.RFQs.FindAsync(rfqId);
            if (rfq == null)
            {
                return NotFound();
            }

            // Update the RFQ with the supplier's price and change status

            rfq.Status = "Quotation Created";

            // Save the changes
            await _context.SaveChangesAsync();

            return RedirectToAction("Index"); // Redirect to a list of processed RFQs or RFQ details
        }
        private string GenerateRandomPassword()
        {
            const int passwordLength = 12;
            const string upperChars = "ABCDEFGHJKLMNOPQRSTUVWXYZ";
            const string lowerChars = "abcdefghijklmnopqrstuvwxyz";
            const string numberChars = "0123456789";
            const string specialChars = "!@#$%^&*?_-";
            const string allValidChars = upperChars + lowerChars + numberChars + specialChars;

            string password;

            do
            {
                password = GeneratePassword(passwordLength, upperChars, lowerChars, numberChars, specialChars, allValidChars);
            }
            while (!IsValidPassword(password)); // Keep generating until it meets all criteria

            return password;
        }


        private string GeneratePassword(int length, string upperChars, string lowerChars, string numberChars, string specialChars, string allValidChars)
        {
            var password = new StringBuilder();
            using (var rng = new RNGCryptoServiceProvider())
            {
                var randomBytes = new byte[length];
                rng.GetBytes(randomBytes);

                // Ensure at least one character from each required group
                password.Append(upperChars[randomBytes[0] % upperChars.Length]);
                password.Append(lowerChars[randomBytes[1] % lowerChars.Length]);
                password.Append(numberChars[randomBytes[2] % numberChars.Length]);
                password.Append(specialChars[randomBytes[3] % specialChars.Length]);

                // Fill the rest of the password with random characters
                for (int i = 4; i < length; i++)
                {
                    int index = randomBytes[i] % allValidChars.Length;
                    password.Append(allValidChars[index]);
                }
            }

            return ShufflePassword(password.ToString());
        }
        private static bool IsValidPassword(string password)
        {
            // Check if the password contains at least one of each required character type
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => "!@#$%^&*?_-".Contains(ch));

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        private static string ShufflePassword(string input)
        {
            var array = input.ToCharArray();
            using (var rng = new RNGCryptoServiceProvider())
            {
                var randomBytes = new byte[array.Length];
                rng.GetBytes(randomBytes);

                for (int i = array.Length - 1; i > 0; i--)
                {
                    int j = randomBytes[i] % (i + 1);
                    (array[i], array[j]) = (array[j], array[i]);
                }
            }

            return new string(array);
        }
    }

}
