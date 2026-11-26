
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudyTracker.Models;
namespace StudyTracker.Controllers;


public class TodosController : Controller
{
    private readonly StudyTrackerContext _context;

    public TodosController(StudyTrackerContext context)
    {
        _context = context;
    }
    private async Task _populateDropdownsAsync(int? selectedCourseId = null, int? selectedCategoryId = null)
    {
        ViewBag.CourseId = new SelectList(
            await _context.Courses.AsNoTracking().ToListAsync(), "Id", "Name", selectedCourseId);

        ViewBag.CategoryList = new SelectList(
            await _context.AssesmentCategories.AsNoTracking().ToListAsync(), "Id", "Name", selectedCategoryId);
    }

    // GET: TODOS
    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;

        // 1. Underdue (Active & time remaining)
        var underdueTodos = await _context.Todo
            .AsNoTracking()
            .Where(t => !t.IsCompleted && t.EndingTime > now)
            .OrderBy(t => t.EndingTime)
            .Include(t => t.Course)
            .Include(t => t.AssesmentCategory)
            .ToListAsync();

        // 2. Overdue (Not completed & deadline passed)
        ViewBag.OverdueTodos = await _context.Todo
            .AsNoTracking()
            .Where(t => !t.IsCompleted && t.EndingTime <= now)
            .OrderBy(t => t.EndingTime)
            .Include(t => t.Course)
            .Include(t => t.AssesmentCategory)
            .ToListAsync();

        // 3. Completed (Finished regardless of time)
        ViewBag.CompletedTodos = await _context.Todo
            .AsNoTracking()
            .Where(t => t.IsCompleted)
            .OrderByDescending(t => t.EndingTime)
            .Include(t => t.Course)
            .Include(t => t.AssesmentCategory)
            .ToListAsync();

        return View(underdueTodos);
    }

    // GET: TODOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var todo = await _context.Todo
            .Include(t => t.Course)
            .Include(t => t.AssesmentCategory)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (todo == null)
        {
            return NotFound();
        }

        return View(todo);
    }

    // GET: TODOS/Create
    // GET: TODOS/Create
    public async Task<IActionResult> Create()
    {
        Todo todo = new Todo();
        await _populateDropdownsAsync(todo.CourseId, todo.AssesmentCategoryId);
        return View(todo);
    }

    // POST: TODOS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CourseId,CourseName,EndingTime,IsCompleted,StartingDate,TimeRemaing,TotalTimeGiven,AssesmentCategoryId")] Todo todo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(todo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await _populateDropdownsAsync(todo.CourseId, todo.AssesmentCategoryId);
        return View(todo);
    }

    // GET: TODOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var todo = await _context.Todo
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (todo == null)
        {
            return NotFound();
        }

        await _populateDropdownsAsync(todo.CourseId, todo.AssesmentCategoryId);
        return View(todo);
    }

    // POST: TODOS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,CourseId,CourseName,EndingTime,IsCompleted,StartingDate,TimeRemaing,TotalTimeGiven,AssesmentCategoryId")] Todo todo)
    {
        if (id != todo.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(todo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoExists(todo.Id))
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

        await _populateDropdownsAsync(todo.CourseId, todo.AssesmentCategoryId);
        return View(todo);
    }

    // GET: TODOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var todo = await _context.Todo
            .Include(t => t.Course)
            .Include(t => t.AssesmentCategory)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (todo == null)
        {
            return NotFound();
        }

        return View(todo);
    }

    // POST: TODOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var todo = await _context.Todo.FindAsync(id);
        if (todo != null)
        {
            _context.Todo.Remove(todo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TodoExists(int? id)
    {
        return _context.Todo.Any(e => e.Id == id);
    }
}
