
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudyTracker.Enum;
using StudyTracker.Models;
using System.ComponentModel;
using System.Reflection;

public class TodosController : Controller
{
    private readonly StudyTrackerContext _context;

    public TodosController(StudyTrackerContext context)
    {
        _context = context;
    }

    // GET: TODOS
    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;

        // 1. Underdue (Active & time remaining)
        var underdueTodos = await _context.Todo
            .Where(t => !t.IsCompleted && t.EndingTime > now)
            .OrderBy(t => t.EndingTime)
            .Include(t => t.Course)
            .ToListAsync();

        // 2. Overdue (Not completed & deadline passed)
        ViewBag.OverdueTodos = await _context.Todo
            .Where(t => !t.IsCompleted && t.EndingTime <= now)
            .OrderBy(t => t.EndingTime)
            .Include(t => t.Course)
            .ToListAsync();

        // 3. Completed (Finished regardless of time)
        ViewBag.CompletedTodos = await _context.Todo
            .Where(t => t.IsCompleted)
            .OrderByDescending(t => t.EndingTime)
            .Include(t => t.Course)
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
            .FirstOrDefaultAsync(m => m.Id == id);
        if (todo == null)
        {
            return NotFound();
        }

        return View(todo);
    }

    // GET: TODOS/Create
    public async Task<IActionResult> CreateAsync()
    {
        ViewBag.courseSelectListItem = await _context.Courses.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToListAsync();


        ViewBag.TaskTypeList = Enum.GetValues<TaskType>()
       .Select(t => new SelectListItem
       {
           Value = ((int)t).ToString(),
           Text = typeof(TaskType)
               .GetField(t.ToString())?
               .GetCustomAttribute<DescriptionAttribute>()?.Description ?? t.ToString()
       }).ToList();


        return View(new Todo());
    }

    // POST: TODOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CourseId,Course,CourseName,TaskType,EndingTime,IsCompleted,StartingDate,TimeRemaing,TotalTimeGiven")] Todo todo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(todo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(todo);
    }

    // GET: TODOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var todo = await _context.Todo.Include(t => t.Course).FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
        {
            return NotFound();
        }
        ViewBag.courseSelectListItem = await _context.Courses.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToListAsync();


        ViewBag.TaskTypeList = Enum.GetValues<TaskType>()
       .Select(t => new SelectListItem
       {
           Value = ((int)t).ToString(),
           Text = typeof(TaskType)
               .GetField(t.ToString())?
               .GetCustomAttribute<DescriptionAttribute>()?.Description ?? t.ToString()
       }).ToList();

        return View(todo);
    }

    // POST: TODOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,CourseId,Course,CourseName,TaskType,EndingTime,IsCompleted,StartingDate,TimeRemaing,TotalTimeGiven")] Todo todo)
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
