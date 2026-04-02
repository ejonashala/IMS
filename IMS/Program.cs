using IMS.Data;
using Microsoft.EntityFrameworkCore;
using IMS.Services;
using IMS.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// SERVICES
// =====================================================


builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages();


// SESSION (THEMELORE PËR LOGIN)
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.Cookie.Name = "IMS.Session";
    options.IdleTimeout = TimeSpan.FromHours(5);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    options.Cookie.SameSite = SameSiteMode.Lax; 
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; 
});

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Application services
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITranslationService, TranslationService>();


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// MIDDLEWARE

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

//app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

// *** AUTH ME SESSION ***
app.UseSession();

// API
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
