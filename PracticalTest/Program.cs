using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PracticalTest.Application.Abstractions.Files;
using PracticalTest.Application.Abstractions.RequestService;
using PracticalTest.Application.Auth;
using PracticalTest.Domain.Entities;
using PracticalTest.Domain.Security;
using PracticalTest.Infrastructure.Auth;
using PracticalTest.Infrastructure.Identity;
using PracticalTest.Infrastructure.Persistence;
using PracticalTest.Infrastructure.Services;
using System;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
     sql => sql.UseCompatibilityLevel(120)));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(opt =>
    {
        opt.Password.RequiredLength = 6;
        opt.Password.RequireNonAlphanumeric = false;
        opt.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.LoginPath = "/Account/Login";
    opt.AccessDeniedPath = "/Account/AccessDenied"; // أو /Account/AccessDenied
    opt.Cookie.Name = "Helpdesk.Auth";
    opt.Cookie.HttpOnly = true;
    opt.SlidingExpiration = true;
    opt.ExpireTimeSpan = TimeSpan.FromHours(8);
    
});

// JWT
builder.Services.AddAuthorization();

builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddScoped<IRequestService, RequestService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();


var jwt = builder.Configuration.GetSection("Jwt");


builder.Services.AddAuthentication(options =>
{
    // MVC uses Identity Cookie by default
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});

builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();
//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));

//    options.AddPolicy("User.Access", p => p.RequireRole(AppRoles.Admin, AppRoles.Manager, AppRoles.User));
//    options.AddPolicy("Manager.Access", p => p.RequireRole(AppRoles.Admin, AppRoles.Manager, AppRoles.Manager));
//    options.AddPolicy("Admin.Access", p => p.RequireRole(AppRoles.Admin, AppRoles.Manager, AppRoles.Admin));

//    // Permissions policies
//foreach (var perm in Permissions.All)
//    options.AddPolicy(perm, p => p.Requirements.Add(new PermissionRequirement(perm)));
//});

var app = builder.Build();
// migrate + seed

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await SeedData.InitializeAsync(scope.ServiceProvider);
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

//app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    //pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();

