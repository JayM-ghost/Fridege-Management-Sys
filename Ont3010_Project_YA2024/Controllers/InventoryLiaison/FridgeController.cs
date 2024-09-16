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

        private bool IsValidImage(IFormFile file)
        {
            var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".gif", ".tif" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension) && file.Length <= 5 * 1024 * 1024; // 5 MB size limit
        }


        private bool IsValidDocument(IFormFile file)
        {
            var allowedExtensions = new[] { ".doc", ".docx", ".xls", ".xlsx", ".pdf", ".ppt", ".pptx" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension) && file.Length <= 10 * 1024 * 1024; // 10 MB size limit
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
        public async Task<IActionResult> Create(Fridge fridge, IFormFile file, IFormFile fridgeImage)
        {
            // Check if the document file is provided
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("file", "Document is required.");
                SetLayoutBasedOnRole();
                await SetLayoutData();
                return View(fridge);
            }

            // Validate the document file
            var allowedExtensions = new[] { ".doc", ".docx", ".xls", ".xlsx", ".pdf", ".ppt", ".pptx" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("file", "Only Word, Excel, PDF, and PowerPoint files are allowed.");
                SetLayoutBasedOnRole();
                await SetLayoutData();
                return View(fridge);
            }

            if (fridge.WarrantyStartDate < DateTime.Now)
            {
                ModelState.AddModelError("WarrantyStartDate", "Warranty start date cannot be in the past.");
            }

            if (fridge.WarrantyEndDate < DateTime.Now)
            {
                ModelState.AddModelError("WarrantyEndDate", "Warranty end date cannot be in the past.");
            }

            if (fridge.WarrantyEndDate < fridge.WarrantyStartDate)
            {
                ModelState.AddModelError("WarrantyEndDate", "Warranty end date cannot be before the start date.");
            }

            var exists = await _context.Fridges.AnyAsync(f => f.ModelType == fridge.ModelType && f.SerialNumber == fridge.SerialNumber);
            if (exists)
            {
                TempData["Error"] = "Fridge with this model and serial number already exists.";
                SetLayoutBasedOnRole();
                await SetLayoutData();
                return View(fridge);
            }

            // Process the document file
            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                fridge.DeliveryDocumentation = memoryStream.ToArray();
                fridge.DeliveryDocumentationFileName = file.FileName;
            }

            // Process the fridge image if provided
            if (fridgeImage != null && fridgeImage.Length > 0)
            {
                if (IsValidImage(fridgeImage))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await fridgeImage.CopyToAsync(memoryStream);
                        fridge.FridgeImage = memoryStream.ToArray();
                        fridge.FridgeImageFileName = fridgeImage.FileName;
                    }
                }
                else
                {
                    ModelState.AddModelError("fridgeImage", "Only valid image files are allowed.");
                    SetLayoutBasedOnRole();
                    await SetLayoutData();
                    return View(fridge);
                }
            }

            fridge.CreatedBy = User.Identity.Name;
            fridge.CreatedDate = DateTime.Now;

            if (!ModelState.IsValid)
            {
                _context.Add(fridge);
                await _context.SaveChangesAsync();
                TempData["created"] = "Fridge created successfully!";
                return RedirectToAction(nameof(Index));
            }

            SetLayoutBasedOnRole();
            await SetLayoutData();
            return View(fridge);
        }


        public async Task<IActionResult> Edit(int id, string serialNumber)
        {
            if (id <= 0 || string.IsNullOrEmpty(serialNumber))
            {
                return NotFound();
            }

            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.FridgeId == id && m.SerialNumber == serialNumber);

            if (fridge == null)
            {
                return NotFound();
            }

            // Assuming you have methods to set layout data
            SetLayoutBasedOnRole();
            await SetLayoutData();

            return View(fridge);
        }

        // POST: Fridge/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string serialNumber, Fridge fridge, IFormFile fridgeImage, IFormFile newDocument, string existingFridgeImage, string existingDocument)
        {
            if (id != fridge.FridgeId || serialNumber != fridge.SerialNumber)
            {
                return NotFound();
            }

            // Validate SerialNumber
            if (string.IsNullOrWhiteSpace(fridge.SerialNumber))
            {
                ModelState.AddModelError("SerialNumber", "Serial number is required.");
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    // Find existing fridge by its composite key (FridgeId and SerialNumber)
                    var existingFridge = await _context.Fridges
                        .AsNoTracking()  // Disable tracking since we will modify the serial number
                        .FirstOrDefaultAsync(f => f.FridgeId == id && f.SerialNumber == serialNumber);

                    if (existingFridge == null)
                    {
                        return NotFound();
                    }

                    // Detach the existing entity from the context
                    _context.Entry(existingFridge).State = EntityState.Detached;

                    // Update fridge properties
                    existingFridge.ModelType = fridge.ModelType;
                    existingFridge.Condition = fridge.Condition;
                    existingFridge.SupplierName = fridge.SupplierName;
                    existingFridge.SupplierContact = fridge.SupplierContact;
                    existingFridge.Note = fridge.Note;
                    existingFridge.IsInStock = fridge.IsInStock;
                    existingFridge.IsScrapped = fridge.IsScrapped;
                    existingFridge.IsAllocated = fridge.IsAllocated;
                    existingFridge.LastModifiedBy = User.Identity.Name;
                    existingFridge.LastModifiedDate = DateTime.Now;

                    // Update the serial number (since it's part of the composite key)
                    existingFridge.SerialNumber = fridge.SerialNumber;

                    // Process fridge image if provided
                    if (fridgeImage != null && fridgeImage.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await fridgeImage.CopyToAsync(memoryStream);
                            existingFridge.FridgeImage = memoryStream.ToArray();
                        }
                    }
                    else if (!string.IsNullOrEmpty(existingFridgeImage))
                    {
                        existingFridge.FridgeImage = Convert.FromBase64String(existingFridgeImage);
                    }

                    // Process document file if provided
                    if (newDocument != null && newDocument.Length > 0)
                    {
                        if (IsValidDocument(newDocument))
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                await newDocument.CopyToAsync(memoryStream);
                                existingFridge.DeliveryDocumentation = memoryStream.ToArray();
                                existingFridge.DeliveryDocumentationFileName = newDocument.FileName;
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("newDocument", "Only valid document files are allowed.");
                            return View(existingFridge);
                        }
                    }
                    else if (!string.IsNullOrEmpty(existingDocument))
                    {
                        existingFridge.DeliveryDocumentation = Convert.FromBase64String(existingDocument);
                    }

                    // Attach the updated entity and mark it as modified
                    _context.Attach(existingFridge).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    TempData["updated"] = "Fridge updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FridgeExists(id, serialNumber))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            SetLayoutBasedOnRole();
            await SetLayoutData();
            return View(fridge);
        }



        // GET: Fridge/Details/5
        public async Task<IActionResult> Details(int id, string serialNumber)
        {
            if (id <= 0 || string.IsNullOrEmpty(serialNumber))
            {
                return NotFound();
            }

            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(f => f.FridgeId == id && f.SerialNumber == serialNumber);

            if (fridge == null)
            {
                return NotFound();
            }


            SetLayoutBasedOnRole();
            await SetLayoutData();
            return View(fridge);
        }

        // GET: Fridge/Delete/5
        public async Task<IActionResult> Delete(int id, string serialNumber)
        {
            if (id <= 0 || string.IsNullOrEmpty(serialNumber))
            {
                return NotFound();
            }

            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.FridgeId == id && m.SerialNumber == serialNumber);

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
        public async Task<IActionResult> DeleteConfirmed(int id, string serialNumber)
        {
            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.FridgeId == id && m.SerialNumber == serialNumber);

            if (fridge != null)
            {
               


                    fridge.IsScrapped = false;
                    fridge.IsInStock = false;
                    fridge.IsDeleted = true;
                _context.Update(fridge);
                await _context.SaveChangesAsync();
                TempData["deleted"] = "Fridge deleted successfully!";
                
            }

            SetLayoutBasedOnRole();
            await SetLayoutData();
            return RedirectToAction(nameof(Index));
        }


        private bool FridgeExists(int id, string serialNumber)
        {
            return _context.Fridges.Any(e => e.FridgeId == id && e.SerialNumber == serialNumber && !e.IsScrapped && e.IsInStock);
        }

        public IActionResult PreviewFile(int id, string serialNumber)
        {
            var fridge = _context.Fridges
                .FirstOrDefault(f => f.FridgeId == id && f.SerialNumber == serialNumber);

            if (fridge != null && fridge.DeliveryDocumentation != null)
            {
                var fileExtension = Path.GetExtension(fridge.DeliveryDocumentationFileName).ToLowerInvariant();
                string contentType;

                switch (fileExtension)
                {
                    case ".pdf":
                        contentType = "application/pdf";
                        break;
                    case ".jpg":
                    case ".jpeg":
                        contentType = "image/jpeg";
                        break;
                    case ".png":
                        contentType = "image/png";
                        break;
                    default:
                        contentType = "application/octet-stream";
                        break;
                }

                Response.Headers.Add("Content-Disposition", $"inline; filename=\"{fridge.DeliveryDocumentationFileName}\"");
                return File(fridge.DeliveryDocumentation, contentType);
            }

            return NotFound();
        }

    }
}