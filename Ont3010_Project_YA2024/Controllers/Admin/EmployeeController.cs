using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.admin;
using System.Security.Cryptography;
using System.Text;

namespace Ont3010_Project_YA2024.Controllers.Admin
{
    [Authorize(Roles = "Administrator")]
    public class EmployeeController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IWebHostEnvironment _webHostEnvironment; 

        public EmployeeController(BusinessService businessService, ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager,
                                  IWebHostEnvironment webHostEnvironment)
                                   : base(businessService, context)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _webHostEnvironment = webHostEnvironment;
        }
        private bool IsValidImage(IFormFile file)
        {
            var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".gif", ".tif" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension) && file.Length <= 5 * 1024 * 1024; // 5 MB size limit
        }
        // GET: Employee Index
       
        public async Task<IActionResult> Index(string searchString, string sortOrder, int page = 1)
        {
            await SetLayoutData();
            ViewData["CurrentSort"] = sortOrder;
            ViewData["FirstNameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "FirstName_desc" : "";
            ViewData["LastNameSortParm"] = sortOrder == "LastName_asc" ? "LastName_desc" : "LastName_asc";
            ViewData["RoleSortParm"] = sortOrder == "Role_asc" ? "Role_desc" : "Role_asc";
            ViewData["DateOfHireSortParm"] = sortOrder == "DateOfHire_asc" ? "DateOfHire_desc" : "DateOfHire_asc";

            var employees = _context.Employees
                .Where(e => !e.IsDeleted); // Filter out soft-deleted employees

            // Search functionality
            if (!string.IsNullOrEmpty(searchString))
            {
                employees = employees.Where(e => e.FirstName.Contains(searchString) || e.LastName.Contains(searchString) || e.Email.Contains(searchString) || e.Role.Contains(searchString));
            }

            // Sorting functionality
            employees = sortOrder switch
            {
                "FirstName_desc" => employees.OrderByDescending(e => e.FirstName),
                "LastName_asc" => employees.OrderBy(e => e.LastName),
                "LastName_desc" => employees.OrderByDescending(e => e.LastName),
                "Role_asc" => employees.OrderBy(e => e.Role),
                "Role_desc" => employees.OrderByDescending(e => e.Role),
                "DateOfHire_asc" => employees.OrderBy(e => e.DateOfHire),
                "DateOfHire_desc" => employees.OrderByDescending(e => e.DateOfHire),
                _ => employees.OrderBy(e => e.FirstName)
            };

            // Pagination functionality
            int pageSize = 10;
            var pagedList = await employees.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewData["SortOrder"] = sortOrder;
            ViewData["CurrentFilter"] = searchString;
            return View(pagedList);
        }

        // GET: Employee Create
      
        public async Task<IActionResult> Create()
        {
            await SetLayoutData();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee, IFormFile profilePhoto)
        {
            if (!ModelState.IsValid)
            {
                // Check if email already exists
                var existingEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email == employee.Email && !e.IsDeleted);

                if (existingEmployee != null)
                {
                    ModelState.AddModelError("Email", "An employee with this email address already exists.");
                    TempData["Error"] = "Please ensure all required fields are filled out correctly.";
                    await SetLayoutData();
                    return View(employee);
                }

                try
                {
                    var generatedPassword = GenerateRandomPassword();
                    var hireDate = DateTime.Now;

                    var newEmployee = new Employee
                    {
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        Email = employee.Email,
                        PhoneNumber = employee.PhoneNumber,
                        DateOfHire = hireDate,
                        Role = employee.Role,
                        Title = employee.Title,
                        Responsibility = employee.Responsibility,
                        Password = generatedPassword,
                        CreatedDate = DateTime.Now,
                        CreatedBy = User.Identity.Name ?? "System",
                        IsDeleted = false
                    };

                    if (profilePhoto != null && profilePhoto.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await profilePhoto.CopyToAsync(memoryStream);
                            newEmployee.ProfilePhoto = memoryStream.ToArray();
                        }
                    }

                    var identityUser = new IdentityUser
                    {
                        UserName = employee.Email,
                        Email = employee.Email
                    };

                    var result = await _userManager.CreateAsync(identityUser, generatedPassword);

                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(identityUser, employee.Role);

                        _context.Employees.Add(newEmployee);
                        await _context.SaveChangesAsync();

                        TempData["generatedPassword"] = generatedPassword;
                        TempData["created"] = "Employee created successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["Error"] = "Error creating user: " + string.Join(", ", result.Errors.Select(e => e.Description));
                        await SetLayoutData();
                        return View(employee);
                    }
                }
                catch (DbUpdateException dbEx)
                {
                    TempData["Error"] = $"A database error occurred while creating the employee: {dbEx.InnerException?.Message ?? dbEx.Message}";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"An unexpected error occurred while creating the employee: {ex.Message}";
                }

                await SetLayoutData();
                return View(employee);
            }

            TempData["Error"] = "Please ensure all required fields are filled out correctly.";
            await SetLayoutData();
            return View(employee);
        }




        // GET: Employee Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Employee ID is not provided.";
                await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }

            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(m => m.EmployeeId == id && !m.IsDeleted);

            if (employee == null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction(nameof(Index));
            }
            await SetLayoutData();
            return View(employee);
        }

        // GET: Employee/Edit/5
       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Employee ID is not provided.";
                await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction(nameof(Index));
            }
            await SetLayoutData();
            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public async Task<IActionResult> Edit(int id, Employee employee, IFormFile profilePhoto)
        {
            if (id != employee.EmployeeId)
            {
                TempData["Error"] = "Employee ID mismatch.";
                await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the errors in the form.";
                await SetLayoutData();
                return View(employee); // Return to the same view with the model to display validation errors
            }

            try
            {
                var existingEmployee = await _context.Employees.FindAsync(id);
                if (existingEmployee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    await SetLayoutData();
                    return RedirectToAction(nameof(Index));
                }

                // Update employee properties
                existingEmployee.FirstName = employee.FirstName;
                existingEmployee.LastName = employee.LastName;
                existingEmployee.Email = employee.Email;
                existingEmployee.PhoneNumber = employee.PhoneNumber;
                existingEmployee.DateOfHire = employee.DateOfHire;
                existingEmployee.Role = employee.Role;
                existingEmployee.Title = employee.Title;
                existingEmployee.Responsibility = employee.Responsibility;
                existingEmployee.ModifiedDate = DateTime.Now;
                existingEmployee.ModifiedBy = User.Identity.Name; // Set modified by user

                // Handle profile photo upload
                if (profilePhoto != null && profilePhoto.Length > 0)
                {
                    if (IsValidImage(profilePhoto))
                    {
                        using (var ms = new MemoryStream())
                        {
                            await profilePhoto.CopyToAsync(ms);
                            existingEmployee.ProfilePhoto = ms.ToArray(); // Store as byte array
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Invalid image file.";
                        return View(employee); // Return to the same view with the model to display validation errors
                    }
                }
                await SetLayoutData();
                _context.Update(existingEmployee);
                await _context.SaveChangesAsync();
                TempData["updated"] = "Employee updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(employee.EmployeeId))
                {
                    TempData["Error"] = "Employee not found.";
                }
                else
                {
                    TempData["Error"] = "An error occurred while updating the employee.";
                }
                await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }
        }





        // GET: Employee Delete
       
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Employee ID is not provided.";
                await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }

            var employee = await _context.Employees
                .AsNoTracking().FirstOrDefaultAsync(m => m.EmployeeId == id && !m.IsDeleted);
            if (employee == null)
            {
                TempData["Error"] = "Employee not found.";
                await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }
            await SetLayoutData();
            return View(employee);
        }

        // POST: Employee Delete Confirmation
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
       
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null || employee.IsDeleted)
            {
                TempData["Error"] = "Employee not found or already deleted.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await SetLayoutData();
                employee.IsDeleted = true;
                _context.Employees.Update(employee);
                await SetLayoutData();
                await _context.SaveChangesAsync();

                TempData["deleted"] = "Employee deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = $"An error occurred while deleting the employee: {ex.Message}";
                return View(employee);
            }
        }

        // POST: Restore a soft-deleted employee
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var employee = await _context.Employees.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.EmployeeId == id && e.IsDeleted);
            if (employee == null)
            {
                TempData["Error"] = "Employee not found or not deleted.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                employee.IsDeleted = false;
                await SetLayoutData();
                _context.Employees.Update(employee);
                await _context.SaveChangesAsync();

                TempData["restored"] = "Employee restored successfully!";
                 await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = $"An error occurred while restoring the employee: {ex.Message}";
                await SetLayoutData();
                return RedirectToAction(nameof(Index));
            }
        }

        private string GenerateRandomPassword()
        {
            try
            {
                const int passwordLength = 12;
                const string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_-";
                var password = new StringBuilder();
                using (var rng = new RNGCryptoServiceProvider())
                {
                    var randomBytes = new byte[passwordLength];
                    rng.GetBytes(randomBytes);

                    for (int i = 0; i < passwordLength; i++)
                    {
                        // Map each byte to a valid character
                        int index = randomBytes[i] % validChars.Length;
                        password.Append(validChars[index]);
                    }
                }

                return password.ToString();
            }
            catch (Exception ex)
            {
                // Log the exception
                // Example: _logger.LogError(ex, "Error generating random password.");
                throw new InvalidOperationException("An error occurred while generating the password.", ex);
            }
        }


        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.EmployeeId == id && !e.IsDeleted);
        }
    }
}
