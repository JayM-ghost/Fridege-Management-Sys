using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.admin;
using Ont3010_Project_YA2024.Models.InventoryLiaison;
using System.Text;

namespace Ont3010_Project_YA2024.Controllers.InventoryLiaison
{
    [Authorize(Roles = "Administrator, Inventory Liaison")]
    public class FridgeController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public FridgeController(BusinessService businessService, ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
             : base(businessService, context)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        private void SetLayoutBasedOnRole()
        {
            if (User.IsInRole("Administrator"))
            {
                ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
            }
            else if (User.IsInRole("Inventory Liaison"))
            {
                ViewData["Layout"] = "~/Views/Shared/_InventoryLiaisonLayout.cshtml";
            }
            else
            {
                ViewData["Layout"] = "~/Views/Shared/_Layout.cshtml";
            }
        }

        // GET: Fridge
        public async Task<IActionResult> Index()
        {
            await SetLayoutData();
            var fridges = await _context.Fridges
                .Where(f => !f.IsScrapped && f.IsInStock)
                .ToListAsync();

            SetLayoutBasedOnRole();
            return View(fridges);
        }

       

        // GET: Fridge/Create
        public async Task<IActionResult> Create()
        {
            SetLayoutBasedOnRole();
            await SetLayoutData();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fridge fridge, IFormFile file)
        {

            // Check if the file is provided
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("file", "Document is required.");
                SetLayoutBasedOnRole();
                await SetLayoutData();
                return View(fridge);
            }

            // Check if the file is a valid type
            var allowedExtensions = new[] { ".doc", ".docx", ".xls", ".xlsx", ".pdf", ".ppt", ".pptx" };
            var fileExtension = Path.GetExtension(file.FileName);
            if (!allowedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("file", "Only Word, Excel, PDF, and PowerPoint files are allowed.");
                SetLayoutBasedOnRole();
                await SetLayoutData();
                return View(fridge);
            }

            // Process the file
            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                fridge.DeliveryDocumentation = memoryStream.ToArray();
                fridge.DeliveryDocumentationFileName = file.FileName;
            }
            fridge.CreatedBy = User.Identity.Name;
            fridge.CreatedDate = DateTime.Now;

            // Check if the model state is valid
            if (ModelState.IsValid)
            {
                SetLayoutBasedOnRole();
                await SetLayoutData();
                TempData["Error"] = "There was a problem creating the fridge.";
                return View(fridge);
            }
            fridge.IsInStock = true;
            _context.Add(fridge);
            await _context.SaveChangesAsync();

            TempData["created"] = "Fridge created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Fridge/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridge = await _context.Fridges.FindAsync(id);
            if (fridge == null || fridge.IsScrapped)
            {
                return NotFound();
            }

            SetLayoutBasedOnRole();
            await SetLayoutData();
            return View(fridge);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Fridge fridge, IFormFile file)
        {
            if (id != fridge.FridgeId)
            {
                return NotFound();
            }

            try
            {
                var existingFridge = await _context.Fridges.FindAsync(id);
                if (existingFridge == null)
                {
                    return NotFound();
                }

                // Process the file if provided
                if (file != null && file.Length > 0)
                {
                    var allowedExtensions = new[] { ".doc", ".docx", ".xls", ".xlsx", ".pdf", ".ppt", ".pptx" };
                    var fileExtension = Path.GetExtension(file.FileName);
                    if (!allowedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError("file", "Only Word, Excel, PDF, and PowerPoint files are allowed.");
                        SetLayoutBasedOnRole();
                        await SetLayoutData();
                        return View(fridge);
                    }

                    using (var memoryStream = new MemoryStream())
                    {
                        await file.CopyToAsync(memoryStream);
                        existingFridge.DeliveryDocumentation = memoryStream.ToArray();
                        existingFridge.DeliveryDocumentationFileName = file.FileName; // Update the file name here
                    }
                }

                // Update fridge properties
                existingFridge.ModelType = fridge.ModelType;
                existingFridge.Condition = fridge.Condition;
                existingFridge.SerialNumber = fridge.SerialNumber;
                existingFridge.SupplierName = fridge.SupplierName;
                existingFridge.SupplierContact = fridge.SupplierContact;
                existingFridge.Note = fridge.Note;
                existingFridge.IsInStock = fridge.IsInStock;
                existingFridge.IsScrapped = fridge.IsScrapped;
                existingFridge.IsAllocated = fridge.IsAllocated;
                existingFridge.LastModifiedBy = User.Identity.Name;
                existingFridge.LastModifiedDate = DateTime.Now;

                // Save changes to the database
                _context.Update(existingFridge);
                await _context.SaveChangesAsync();

                TempData["updated"] = "Fridge updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FridgeExists(fridge.FridgeId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem updating the fridge.";
                SetLayoutBasedOnRole();
                await SetLayoutData();
                return View(fridge);
            }
        }




        // GET: Fridge/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.FridgeId == id && !m.IsScrapped && m.IsInStock);
            if (fridge == null)
            {
                return NotFound();
            }

            SetLayoutBasedOnRole();
            await SetLayoutData();
            return View(fridge);
        }
        // GET: Fridge/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.FridgeId == id && !m.IsScrapped && m.IsInStock);
            if (fridge == null)
            {
                return NotFound();
            }

            SetLayoutBasedOnRole();
            await SetLayoutData();
            return View(fridge);
        }

        // POST: Fridge/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fridge = await _context.Fridges.FindAsync(id);
            if (fridge != null)
            {
               


                    fridge.IsScrapped = true;
                    fridge.IsInStock = false;
                    _context.Update(fridge);
                    await _context.SaveChangesAsync();
                    TempData["deleted"] = "Fridge deleted successfully!";
                
            }

            SetLayoutBasedOnRole();
            await SetLayoutData();
            return RedirectToAction(nameof(Index));
        }


        private bool FridgeExists(int id)
        {
            return _context.Fridges.Any(e => e.FridgeId == id && !e.IsScrapped && e.IsInStock);
        }

        public IActionResult PreviewFile(int id)
        {
            var fridge = _context.Fridges.Find(id);
            if (fridge != null && fridge.DeliveryDocumentation != null)
            {
                string fileType = MimeTypes.GetMimeType(fridge.DeliveryDocumentationFileName);
                Response.Headers.Add("Content-Disposition", $"inline; filename={fridge.DeliveryDocumentationFileName}");
                return File(fridge.DeliveryDocumentation, fileType);
            }
            return NotFound();
        }

    }
}
