using Microsoft.EntityFrameworkCore;
using DAL.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 👉 ĐĂNG KÝ DbContext
builder.Services.AddDbContext<FitConnectDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("FitConnectDB")
    )
);

var app = builder.Build();

// 👉 TEST KẾT NỐI DATABASE
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FitConnectDbContext>();

    if (!context.Database.CanConnect())
    {
        throw new Exception("❌ Không kết nối được database");
    }

    var logger = scope.ServiceProvider
    .GetRequiredService<ILogger<Program>>();

    logger.LogInformation("✅ Database kết nối OK");

}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
