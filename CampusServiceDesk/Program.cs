using Microsoft.EntityFrameworkCore;
using CampusServiceDesk.Data;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

// Configure SQLite database
builder.Services.AddDbContext<CampusDbContext>(options =>
    options.UseSqlite("Data Source=CampusServiceDesk.db"));

var app = builder.Build();

// Create database and table automatically
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CampusDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();