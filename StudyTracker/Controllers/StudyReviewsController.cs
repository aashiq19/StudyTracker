using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace StudyTracker.Controllers;

public class StudyReviewsController : Controller
{
    private readonly StudyTrackerContext _context;

    public StudyReviewsController(StudyTrackerContext context)
    {
        _context = context;
    }

    // GET: StudyReviews (Revision Notebook)
    public async Task<IActionResult> Index(int? courseId, string status = "all")
    {
        ViewBag.Courses = new SelectList(
            await _context.Courses.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", courseId);
        ViewBag.SelectedStatus = status;

        var query = _context.StudySessions
            .AsNoTrackingWithIdentityResolution()
            .Include(s => s.Course)
            .Include(s => s.Reviews.OrderBy(r => r.IntervalDays))
            .Where(s => s.Reviews.Any());

        if (courseId.HasValue)
        {
            query = query.Where(s => s.CourseId == courseId.Value);
        }

        var today = DateTime.Now.Date;
        if (status == "due")
        {
            query = query.Where(s => s.Reviews.Any(r => !r.IsReviewed && r.DueDate.Date <= today));
        }
        else if (status == "active")
        {
            query = query.Where(s => s.Reviews.Any(r => !r.IsReviewed));
        }
        else if (status == "completed")
        {
            query = query.Where(s => s.Reviews.All(r => r.IsReviewed));
        }

        // Order sessions by their earliest pending review date, then newest study sessions
        var sessions = await query
            .OrderBy(s => s.Reviews.Where(r => !r.IsReviewed).Select(r => (DateTime?)r.DueDate).Min() ?? DateTime.MaxValue)
            .ThenByDescending(s => s.StartTime)
            .ToListAsync();

        return View(sessions);
    }

    // POST: StudyReviews/CompleteOrUpdateNote/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteOrUpdateNote(int id, string? notes, bool markReviewed = true)
    {
        var review = await _context.StudyReviews.FindAsync(id);
        if (review != null)
        {
            if (markReviewed && !review.IsReviewed)
            {
                review.IsReviewed = true;
                review.ReviewedAt = DateTime.Now;
            }
            review.Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
            _context.Update(review);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
