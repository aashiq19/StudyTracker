using Microsoft.EntityFrameworkCore;
using StudyTracker.Service;
using StudyTracker.ServiceContracts;

var builder = WebApplication.CreateBuilder(args);
//var connectionString = builder.Configuration.GetConnectionString("StudyTrackerContext") ?? throw new InvalidOperationException("Connection string 'StudyTrackerContext' not found.");

//builder.Services.AddDbContext<StudyTrackerContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<StudyTrackerContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))); // for sqlite



// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ITodoService, TodoService>();

var app = builder.Build();

//for sqlite
// Automatically create StudyTracker.db and its tables if they don't exist yet
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudyTrackerContext>();
    db.Database.EnsureCreated();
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
