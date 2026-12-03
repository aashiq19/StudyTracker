using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Automatically resolves to C:\Users\<Name>\AppData\Local\StudyTracker on any Windows PC
var appDataFolder = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "StudyTracker/devDB");

Directory.CreateDirectory(appDataFolder); // Creates the folder automatically if missing

var dbPath = Path.Combine(appDataFolder, "StudyTracker.db");

builder.Services.AddDbContext<StudyTrackerContext>(options =>
    options.UseSqlite($"Data Source={dbPath}").UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

//for sqlite
// Automatically create StudyTracker.db and its tables if they don't exist yet
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudyTrackerContext>();
    db.Database.Migrate();   // replaces EnsureCreated()

    if (app.Environment.IsDevelopment())
    {
        // DbSeeder.SeedTestData(db);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
