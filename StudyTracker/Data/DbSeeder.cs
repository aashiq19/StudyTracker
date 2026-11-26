using StudyTracker.Models;

namespace StudyTracker.Data;

public class DbSeeder
{
    public static void SeedTestData(StudyTrackerContext context)
    {
        // =====================================================================
        // CHANGE THIS SINGLE DATE VARIABLE ANYTIME TO RE-TEST DIFFERENT DAYS
        // =====================================================================
        DateTime baseDate = new DateTime(2026, 11, 26); // Default: Today (Nov 26, 2026)

        // Prevent duplicate seeding if test courses already exist
        if (context.Courses.Any())
        {
            return;
        }

        // 1. Seed Sample Courses
        var cse340 = new Course { Name = "CSE 340 - Database Systems" };
        var cse341 = new Course { Name = "CSE 341 - Algorithms" };
        var mat215 = new Course { Name = "MAT 215 - Linear Algebra" };

        context.Courses.AddRange(cse340, cse341, mat215);
        context.SaveChanges();

        // 2. Seed Todos (Overdue, Upcoming, and Completed relative to baseDate)
        context.Todo.AddRange(
            new Todo
            {
                CourseId = cse340.Id,
                AssesmentCategoryId = 1, // Assignment
                StartingDate = baseDate.AddDays(-5),
                EndingTime = baseDate.AddDays(-1).AddHours(23), // Overdue
                IsCompleted = false
            },
            new Todo
            {
                CourseId = cse341.Id,
                AssesmentCategoryId = 2, // Quiz
                StartingDate = baseDate.AddDays(-2),
                EndingTime = baseDate.AddDays(2).AddHours(14), // Due in 2 days
                IsCompleted = false
            },
            new Todo
            {
                CourseId = cse340.Id,
                AssesmentCategoryId = 5, // Lab Assignment
                StartingDate = baseDate.AddDays(-1),
                EndingTime = baseDate.AddDays(5).AddHours(23), // Due in 5 days
                IsCompleted = false
            },
            new Todo
            {
                CourseId = mat215.Id,
                AssesmentCategoryId = 3, // Mid
                StartingDate = baseDate.AddDays(-10),
                EndingTime = baseDate.AddDays(-3),
                IsCompleted = true // Completed
            }
        );

        // 3. Seed Study Sessions (Across the week & today for charts + daily goal)
        var session1 = new StudySession
        {
            Id = Guid.NewGuid(),
            CourseId = cse340.Id,
            Description = "Normalization (1NF, 2NF, 3NF, BCNF)",
            StartTime = baseDate.AddDays(-7).AddHours(10), // 7 days ago
            EndTime = baseDate.AddDays(-7).AddHours(12)     // 2 hrs
        };

        var session2 = new StudySession
        {
            Id = Guid.NewGuid(),
            CourseId = cse341.Id,
            Description = "Dynamic Programming - Knapsack & LCS",
            StartTime = baseDate.AddDays(-3).AddHours(15), // 3 days ago
            EndTime = baseDate.AddDays(-3).AddHours(17).AddMinutes(30) // 2.5 hrs
        };

        var session3 = new StudySession
        {
            Id = Guid.NewGuid(),
            CourseId = mat215.Id,
            Description = "Eigenvalues and Eigenvectors",
            StartTime = baseDate.AddDays(-1).AddHours(18), // Yesterday
            EndTime = baseDate.AddDays(-1).AddHours(19).AddMinutes(30) // 1.5 hrs
        };

        var sessionToday = new StudySession
        {
            Id = Guid.NewGuid(),
            CourseId = cse340.Id,
            Description = "SQL Joins & Indexing Practice",
            StartTime = baseDate.AddHours(9),             // Today
            EndTime = baseDate.AddHours(11).AddMinutes(30) // 2.5 hrs (63% of 4h goal)
        };

        context.StudySessions.AddRange(session1, session2, session3, sessionToday);
        context.SaveChanges();

        // 4. Seed Spaced Repetition Reviews (Tests 3rd Review showing Day +1 and Day +3 notes!)
        int[] intervals = { 1, 3, 7, 14, 30 };
        foreach (var days in intervals)
        {
            context.StudyReviews.Add(new StudyReview
            {
                StudySessionId = session1.Id,
                IntervalDays = days,
                DueDate = session1.StartTime.Date.AddDays(days), // Day +7 lands right on baseDate!
                IsReviewed = days < 7, // Day +1 and Day +3 are already reviewed
                ReviewedAt = days < 7 ? session1.StartTime.Date.AddDays(days).AddHours(20) : null,
                Notes = days switch
                {
                    1 => "Struggled with BCNF decomposition rules—re-check candidate keys.",
                    3 => "Candidate keys are clear now, need one more pass on lossless join.",
                    _ => null
                }
            });
        }

        // Also seed a Day +3 review due today for session2
        foreach (var days in intervals)
        {
            context.StudyReviews.Add(new StudyReview
            {
                StudySessionId = session2.Id,
                IntervalDays = days,
                DueDate = session2.StartTime.Date.AddDays(days), // Day +3 lands right on baseDate!
                IsReviewed = days < 3,
                ReviewedAt = days < 3 ? session2.StartTime.Date.AddDays(days).AddHours(21) : null,
                Notes = days == 1 ? "Write out the 2D DP table state transition from memory." : null
            });
        }

        context.SaveChanges();
    }
}