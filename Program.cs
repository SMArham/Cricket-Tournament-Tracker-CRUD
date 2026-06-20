using CricketTournamentTracker.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// SQL Server Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Error Handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Session
app.UseSession();

app.UseAuthorization();

// Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Auto-seed default admin user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<CricketTournamentTracker.Data.ApplicationDbContext>();
        context.Database.EnsureCreated();
        var adminEmail = "admin@gmail.com";
        var admin = context.AppUsers.FirstOrDefault(x => x.Email == adminEmail);
        if (admin == null)
        {
            context.AppUsers.Add(new CricketTournamentTracker.Models.AppUser
            {
                FullName = "Admin",
                Email = adminEmail,
                PasswordHash = "c1c224b03cd9bc7b6a86d77f5dace40191766c485cd55dc48caf9ac873335d6f", // Hash of "Admin"
                Role = "Admin",
                CreatedAt = DateTime.Now,
                IsActive = true
            });
            context.SaveChanges();
        }
        else
        {
            bool modified = false;
            if (admin.Role != "Admin")
            {
                admin.Role = "Admin";
                modified = true;
            }
            if (admin.PasswordHash == "f6e0a1e2ac41945a9aa7ff8a8aaa0ceb123bcc981a929ad3c8e44c219cb8a509")
            {
                admin.PasswordHash = "c1c224b03cd9bc7b6a86d77f5dace40191766c485cd55dc48caf9ac873335d6f";
                modified = true;
            }
            if (modified)
            {
                context.SaveChanges();
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error during seeding: {ex.Message}");
    }
}

app.Run();