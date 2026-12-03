using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudyTracker.Models;
using StudyTracker.Models.ViewModels;

namespace StudyTracker.Controllers;

public class StudySessionsController : Controller
{
    private readonly StudyTrackerContext _context;


    public StudySessionsController(StudyTrackerContext context)
    {
        _context = context;
    }

    // GET: StudySessions/Report
    // GET: StudySessions/Report?year=2026&month=11&week=2
    [Route("/")]
    [Route("index")]
    public async Task<IActionResult> Index(int? year, int? month, int? week)
    {
        var now = DateTime.Now;
        int targetYear = year ?? now.Year;
        int targetMonth = month ?? now.Month;



        var startOfMonth = new DateTime(targetYear, targetMonth, 1);
        var endOfMonth = startOfMonth.AddMonths(1);

        // Build Month dropdown (last 12 months)
        var monthOptions = Enumerable.Range(0, 12)
            .Select(i => now.AddMonths(-i))
            .Select(d => new SelectListItem
            {
                Value = $"{d.Year}-{d.Month}",
                Text = d.ToString("MMMM yyyy"),
                Selected = (d.Year == targetYear && d.Month == targetMonth)
            })
            .ToList();

        // Build Week ranges inside the selected month (Week 1: days 1-7, Week 2: 8-14, etc.)
        int daysInMonth = DateTime.DaysInMonth(targetYear, targetMonth);
        int totalWeeks = (int)Math.Ceiling(daysInMonth / 7.0);

        // Default to current week if viewing the current month and no week was specified
        int targetWeek = week ?? ((targetYear == now.Year && targetMonth == now.Month)
            ? (int)Math.Ceiling(now.Day / 7.0)
            : 1);

        var weekOptions = new List<SelectListItem>
    {
        new SelectListItem { Value = "0", Text = "All Weeks (Full Month)", Selected = targetWeek == 0 }
    };

        for (int w = 1; w <= totalWeeks; w++)
        {
            int startDay = (w - 1) * 7 + 1;
            int endDay = Math.Min(w * 7, daysInMonth);
            weekOptions.Add(new SelectListItem
            {
                Value = w.ToString(),
                Text = $"Week {w} ({startOfMonth:MMM} {startDay} – {endDay})",
                Selected = (targetWeek == w)
            });
        }

        // Fetch all sessions for the selected month
        var monthSessions = await _context.StudySessions
            .Include(s => s.Course)
            .Include(s => s.Reviews)
            .Where(s => s.StartTime >= startOfMonth && s.StartTime < endOfMonth)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();

        // Determine date range for the selected week
        DateTime weekStart = targetWeek > 0 ? startOfMonth.AddDays((targetWeek - 1) * 7) : startOfMonth;
        DateTime weekEnd = targetWeek > 0 ? weekStart.AddDays(7) : endOfMonth;
        if (weekEnd > endOfMonth) weekEnd = endOfMonth;

        var weekSessions = monthSessions
            .Where(s => s.StartTime >= weekStart && s.StartTime < weekEnd)
            .ToList();
        // Build daily chart points for the selected week (or full month if week == 0)
        var chartLabels = new List<string>();
        var chartHours = new List<double>();

        for (var day = weekStart.Date; day < weekEnd.Date; day = day.AddDays(1))
        {
            chartLabels.Add(day.ToString("ddd, dd MMM")); // e.g., "Sun, 15 Nov"
            double mins = monthSessions
                .Where(s => s.StartTime.Date == day)
                .Sum(s => s.DurationMinutes);
            chartHours.Add(Math.Round(mins / 60.0, 2)); // Convert to hours
        }

        // Fetch Today's sessions directly so Today's Goal works even if viewing a past month
        var startOfToday = now.Date;
        var endOfToday = startOfToday.AddDays(1);
        double todayMinutes = (await _context.StudySessions
            .Where(s => s.StartTime >= startOfToday && s.StartTime < endOfToday)
            .ToListAsync())
            .Sum(s => s.DurationMinutes);

        var tomorrow = now.Date.AddDays(1);
        var dueReviews = await _context.StudyReviews
            .AsNoTrackingWithIdentityResolution()
            .Include(r => r.StudySession)
            .ThenInclude(s => s!.Course)
            .Include(r => r.StudySession)
            .ThenInclude(s => s!.Reviews)
            .Where(r => !r.IsReviewed && r.DueDate < tomorrow)
            .OrderBy(r => r.DueDate)
            .ThenBy(r => r.IntervalDays)
            .ToListAsync();




        var viewModel = new StudyReportViewModel
        {
            SelectedYear = targetYear,
            SelectedMonth = targetMonth,
            SelectedWeek = targetWeek,
            MonthOptions = monthOptions,
            WeekOptions = weekOptions,

            TodayMinutes = todayMinutes,
            WeeklyMinutes = weekSessions.Sum(s => s.DurationMinutes),
            MonthlyMinutes = monthSessions.Sum(s => s.DurationMinutes),

            CourseBreakdown = monthSessions
                .GroupBy(s => s.Course?.Name ?? "Uncategorized")
                .Select(g => new CourseStudySummary
                {
                    CourseName = g.Key,
                    WeeklyMinutes = g.Where(s => s.StartTime >= weekStart && s.StartTime < weekEnd)
                                     .Sum(s => s.DurationMinutes),
                    MonthlyMinutes = g.Sum(s => s.DurationMinutes)
                })
                .OrderByDescending(c => c.MonthlyMinutes)
                .ToList(),

            // Show sessions for the selected week (or full month if "All Weeks" is chosen)
            FilteredSessions = targetWeek > 0 ? weekSessions : monthSessions,

            ChartLabels = chartLabels,
            ChartHours = chartHours,

            DueReviews = dueReviews,
        };

        return View(viewModel);
    }


    // GET: StudySessions/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.CourseList = await _context.Courses
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
        return View(new StudySession());
    }

    // POST: StudySessions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudySession session)
    {
        if (session.EndTime <= session.StartTime)
        {
            ModelState.AddModelError("EndTime", "End time must be after start time.");
        }

        if (ModelState.IsValid)
        {
            session.Id = Guid.NewGuid();
            _context.Add(session);
            await _context.SaveChangesAsync();

            if (session.EnableSpacedRepetition)
            {
                int[] intervals = { 1, 3, 7, 14, 30 };
                var reviews = intervals.Select(days => new StudyReview
                {
                    StudySessionId = session.Id,
                    IntervalDays = days,
                    DueDate = session.StartTime.Date.AddDays(days),
                    IsReviewed = false
                });

                _context.StudyReviews.AddRange(reviews);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        ViewBag.CourseList = await _context.Courses
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
        return View(session);
    }
    // GET: StudySessions/Edit/{id}
    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();

        var session = await _context.StudySessions.FindAsync(id);
        if (session == null) return NotFound();

        ViewBag.CourseList = await _context.Courses
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();

        return View(session);
    }

    // POST: StudySessions/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, StudySession session)
    {
        if (id != session.Id) return NotFound();

        if (session.EndTime <= session.StartTime)
        {
            ModelState.AddModelError("EndTime", "End time must be after start time.");
        }

        if (ModelState.IsValid)
        {
            _context.Update(session);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CourseList = await _context.Courses
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();

        return View(session);
    }

    // POST: StudySessions/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var session = await _context.StudySessions.FindAsync(id);
        if (session != null)
        {
            _context.StudySessions.Remove(session);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }



    // POST: StudySessions/ScheduleReviews/5 (For existing sessions)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ScheduleReviews(Guid id)
    {
        var session = await _context.StudySessions
            .Include(s => s.Reviews)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session != null && !session.Reviews.Any())
        {
            int[] intervals = { 1, 3, 7, 14, 30 };
            var reviews = intervals.Select(days => new StudyReview
            {
                StudySessionId = session.Id,
                IntervalDays = days,
                DueDate = session.StartTime.Date.AddDays(days),
                IsReviewed = false
            });

            _context.StudyReviews.AddRange(reviews);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }


    // POST: StudySessions/CompleteReview/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteReview(int id, string? notes)
    {
        var review = await _context.StudyReviews.FindAsync(id);
        if (review != null)
        {
            review.IsReviewed = true;
            review.ReviewedAt = DateTime.Now;
            review.Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
            _context.Update(review);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
    // GET: StudySessions/BackupDatabase
    [HttpGet]
    public async Task<IActionResult> BackupDatabase()
    {
        var tempBackupPath = Path.Combine(
            Path.GetTempPath(),
            $"StudyTracker_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");

        // VACUUM INTO creates a clean, consistent snapshot even while the app & WAL mode are active
        await _context.Database.ExecuteSqlRawAsync($"VACUUM INTO '{tempBackupPath.Replace("'", "''")}'");

        var fileBytes = await System.IO.File.ReadAllBytesAsync(tempBackupPath);
        System.IO.File.Delete(tempBackupPath);

        var downloadName = $"StudyTracker_Backup_{DateTime.Now:yyyy-MM-dd}.db";
        return File(fileBytes, "application/octet-stream", downloadName);
    }

}