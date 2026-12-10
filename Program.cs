using Academia.Data;
using Academia.Models;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString =
    $"Server=tcp:{Environment.GetEnvironmentVariable("CHAVE_SERVER")},{Environment.GetEnvironmentVariable("CHAVE_PORT")};" +
    $"Database={Environment.GetEnvironmentVariable("CHAVE_DATABASE")};" +
    $"User Id={Environment.GetEnvironmentVariable("CHAVE_USER")};" +
    $"Password={Environment.GetEnvironmentVariable("CHAVE_PASSWORD")};" +
    "Encrypt=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<AcademiaContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();

builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

await IdentityInitializer.InitializeAsync(app.Services);


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
