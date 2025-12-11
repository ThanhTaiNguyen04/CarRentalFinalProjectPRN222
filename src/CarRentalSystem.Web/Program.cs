using CarRentalSystem.Data;
using CarRentalSystem.Data.Repositories;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.Interfaces;
using CarRentalSystem.Services.Services;
using CarRentalSystem.Web.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<CarRentalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Repository Pattern
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add AutoMapper
var mapperConfig = new AutoMapper.MapperConfiguration(cfg =>
{
    cfg.AddProfile(new CarRentalSystem.Services.MappingProfile());
});
builder.Services.AddSingleton(mapperConfig.CreateMapper());

// Add Business Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<ICarCategoryService, CarCategoryService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IDiscountCodeService, DiscountCodeService>();
builder.Services.AddScoped<IMaintenanceService, MaintenanceService>();
builder.Services.AddScoped<IUserService, UserService>();

// Add Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add SignalR
builder.Services.AddSignalR();

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Seed default Staff and Admin accounts
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CarRentalDbContext>();
    
    // Staff Account
    var staffEmail = "staff@carrental.com";
    if (!context.Users.Any(u => u.Email == staffEmail))
    {
        var staff = new CarRentalSystem.Data.Entities.User
        {
            FullName = "Staff Account",
            Email = staffEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
            PhoneNumber = "0900000001",
            Address = "Car Rental System Office",
            Role = "Staff",
            CreatedAt = DateTime.Now
        };
        context.Users.Add(staff);
    }
    
    // Admin Account
    var adminEmail = "admin@carrental.com";
    var existingAdmin = context.Users.FirstOrDefault(u => u.Email == adminEmail);
    if (existingAdmin != null)
    {
        existingAdmin.Role = "Admin";
        existingAdmin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
    }
    else
    {
        var admin = new CarRentalSystem.Data.Entities.User
        {
            FullName = "Admin Account",
            Email = adminEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            PhoneNumber = "0900000000",
            Address = "Car Rental System Office",
            Role = "Admin",
            CreatedAt = DateTime.Now
        };
        context.Users.Add(admin);
    }
    
    context.SaveChanges();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapRazorPages();
app.MapHub<NotificationHub>("/notificationHub");

app.Run();
