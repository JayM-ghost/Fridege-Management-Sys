using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Data.Notifications;
using Ont3010_Project_YA2024.Models.Purchasing_manager;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class DeliveryNoteController : BaseController
{
    private readonly ApplicationDbContext _context;

    public DeliveryNoteController(BusinessService businessService, ApplicationDbContext context, INotificationService notificationService)
             : base(businessService, context, notificationService)
    {
        _context = context;
    }

    // GET: DeliveryNote/Create
    
    public IActionResult Create()
    {
        
        return View();
    }

    // POST: DeliveryNote/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DeliveryNote deliveryNote)
    {
        try
        {
            if (ModelState.IsValid)
            {
                return View(deliveryNote); // Return the view with the delivery note to show validation errors
            }

            // Add the delivery note if the model state is valid
            _context.DeliveryNotes.Add(deliveryNote);
            await _context.SaveChangesAsync();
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
        return RedirectToAction("Index");
    }

    // GET: DeliveryNote/Index
    public async Task<IActionResult> Index()
    {
        var deliveryNotes = await _context.DeliveryNotes.ToListAsync();
        return View(deliveryNotes);
    }
    public async Task<IActionResult> Delete(int id)
    {
        var deliveryNote = await _context.DeliveryNotes.FindAsync(id);
        if (deliveryNote == null)
        {
            return NotFound();
        }
        await SetLayoutData();
        return View(deliveryNote);
    }

    // POST: DeliveryNote/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deliveryNote = await _context.DeliveryNotes.FindAsync(id);
        if (deliveryNote != null)
        {
            _context.DeliveryNotes.Remove(deliveryNote);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
        // Details, Edit, and Delete actions would follow a similar pattern

    }
    // GET: DeliveryNote/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var deliveryNote = await _context.DeliveryNotes.FindAsync(id);
        if (deliveryNote == null)
        {
            return NotFound();
        }
        return View(deliveryNote);
    }
    // GET: DeliveryNote/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var deliveryNote = await _context.DeliveryNotes.FindAsync(id);
        if (deliveryNote == null)
        {
            return NotFound();
        }
        return View(deliveryNote);
    }

    // POST: DeliveryNote/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DeliveryNote deliveryNote)
    {
        if (id != deliveryNote.DeliveryNoteId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(deliveryNote);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DeliveryNoteExists(deliveryNote.DeliveryNoteId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(deliveryNote);
    }

    private bool DeliveryNoteExists(int id)
    {
        return _context.DeliveryNotes.Any(e => e.DeliveryNoteId == id);
    }
}
