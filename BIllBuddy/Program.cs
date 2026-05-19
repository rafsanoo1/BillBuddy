using Microsoft.EntityFrameworkCore;
using BillBuddy.DAL.EF;
using BillBuddy.DAL.Repositories;
using BillBuddy.BLL.Interfaces;
using BillBuddy.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BillBuddyDbContext >(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BillBuddyDBContext")));
builder.Services.AddScoped(typeof(IBillBuddyRepo<>), typeof(BillBuddyRepo<>));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBillService, BillService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IAuthService, AuthService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
