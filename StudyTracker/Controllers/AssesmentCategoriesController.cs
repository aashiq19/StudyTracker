
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyTracker.Models;
namespace StudyTracker.Controllers;


public class AssesmentCategoriesController : Controller
{
    private readonly StudyTrackerContext _context;

    public AssesmentCategoriesController(StudyTrackerContext context)
    {
        _context = context;
    }

    // GET: ASSESMENTCATEGORYS
    public async Task<IActionResult> Index()
    {
        return View(await _context.AssesmentCategories.ToListAsync());
    }

    // GET: ASSESMENTCATEGORYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var assesmentcategory = await _context.AssesmentCategories
            .FirstOrDefaultAsync(m => m.Id == id);
        if (assesmentcategory == null)
        {
            return NotFound();
        }

        return View(assesmentcategory);
    }

    // GET: ASSESMENTCATEGORYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ASSESMENTCATEGORYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name")] AssesmentCategory assesmentcategory)
    {
        if (ModelState.IsValid)
        {
            _context.Add(assesmentcategory);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(assesmentcategory);
    }

    // GET: ASSESMENTCATEGORYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var assesmentcategory = await _context.AssesmentCategories.FindAsync(id);
        if (assesmentcategory == null)
        {
            return NotFound();
        }
        return View(assesmentcategory);
    }

    // POST: ASSESMENTCATEGORYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name")] AssesmentCategory assesmentcategory)
    {
        if (id != assesmentcategory.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(assesmentcategory);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AssesmentCategoryExists(assesmentcategory.Id))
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
        return View(assesmentcategory);
    }

    // GET: ASSESMENTCATEGORYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var assesmentcategory = await _context.AssesmentCategories
            .FirstOrDefaultAsync(m => m.Id == id);
        if (assesmentcategory == null)
        {
            return NotFound();
        }

        return View(assesmentcategory);
    }

    // POST: ASSESMENTCATEGORYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var assesmentcategory = await _context.AssesmentCategories.FindAsync(id);
        if (assesmentcategory != null)
        {
            _context.AssesmentCategories.Remove(assesmentcategory);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AssesmentCategoryExists(int? id)
    {
        return _context.AssesmentCategories.Any(e => e.Id == id);
    }
}
