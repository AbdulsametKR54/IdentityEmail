using IdentityEmail.Context;
using IdentityEmail.Entities;
using IdentityEmail.Services;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EmailContext>();

builder.Services.AddIdentity<AppUser, IdentityRole>(o => o.User.RequireUniqueEmail = true)
    .AddEntityFrameworkStores<EmailContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<EmailService>();

// Identity kilitlenme (Lockout) ayarlarý
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10); // 10 dakika kilitli kalýr
    options.Lockout.MaxFailedAccessAttempts = 5;                       // 5 yanlýþ denemede kilitlenir
    options.Lockout.AllowedForNewUsers = true;                         // Yeni kullanýcýlar için de aktif
});

// Application Cookie (Beni Hatýrla & Giriþ Yolu) ayarlarý
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login/SignIn";
    options.LogoutPath = "/Login/LogOut";
    options.AccessDeniedPath = "/Login/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(14); // Beni Hatýrla seçiliyse 14 gün açýk kalýr
    options.SlidingExpiration = true;               // Kullanýcý aktif oldukça süreyi yeniler
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/ErrorPages/Page{0}", "?statusCode={0}");

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
