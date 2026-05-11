using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using PracticalTest.Domain.Entities;
using PracticalTest.Domain.Security;
using PracticalTest.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Infrastructure.Persistence
{
    public static class SeedData
    {
        //public static async Task InitializeAsync(IServiceProvider sp)
        //{
        //    var db = sp.GetRequiredService<ApplicationDbContext>();
        //    var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        //    var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();

        //    // ============================
        //    // 1) Roles
        //    // ============================
        //    foreach (var r in AppRoles.All)
        //    {
        //        if (!await roleManager.RoleExistsAsync(r))
        //            await roleManager.CreateAsync(new IdentityRole(r));
        //    }

        //    // helper: add permission claims to role
        //    static async Task EnsureRolePerm(RoleManager<IdentityRole> roleMgr, string roleName, params string[] perms)
        //    {
        //        var role = await roleMgr.FindByNameAsync(roleName);
        //        if (role == null) return;

        //        var claims = await roleMgr.GetClaimsAsync(role);

        //        foreach (var p in perms)
        //        {
        //            if (!claims.Any(c => c.Type == "perm" && c.Value == p))
        //                await roleMgr.AddClaimAsync(role, new Claim("perm", p));
        //        }
        //    }

        //    // Admin => everything
        //    await EnsureRolePerm(roleManager, AppRoles.Admin, Permissions.All);
        //    // ============================
        //    // 5) Admin user
        //    // ============================
        //    var adminEmail = "admin@cashierpro.local";
        //    var admin = await userManager.FindByEmailAsync(adminEmail);

        //    if (admin is null)
        //    {
        //        admin = new ApplicationUser
        //        {
        //            UserName = adminEmail,
        //            Email = adminEmail,
        //            FullName = "System Admin",
        //          //  TenantId = tenant.Id,
        //          //  BranchId = branch.Id,
        //            EmailConfirmed = true,
        //            IsActive = true
        //        };

        //        var created = await userManager.CreateAsync(admin, "Admin@123");
        //        if (created.Succeeded)
        //            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        //    }
        //    else
        //    {
        //        // ensure admin role exists for existing admin
        //        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
        //            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        //    }
        //}

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var passwordHasher = serviceProvider.GetRequiredService<IPasswordHasher<AppUser>>();

            if (!await db.Roles.AnyAsync())
            {
                db.Roles.AddRange(
                    new Role { Name = "Admin" },
                    new Role { Name = "Employee" });

                await db.SaveChangesAsync();
            }

            if (!await db.Users.AnyAsync())
            {
                var adminRole = await db.Roles.SingleAsync(x => x.Name == "Admin");
                var employeeRole = await db.Roles.SingleAsync(x => x.Name == "Employee");

                var admin = new AppUser
                {
                    FullName = "System Admin",
                    Email = "admin@test.com",
                    RoleId = adminRole.Id,
                    IsActive = true
                };
                admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");

                var employee = new AppUser
                {
                    FullName = "Test Employee",
                    Email = "employee@test.com",
                    RoleId = employeeRole.Id,
                    IsActive = true
                };
                employee.PasswordHash = passwordHasher.HashPassword(employee, "Employee@123");

                db.Users.AddRange(admin, employee);
                await db.SaveChangesAsync();
            }
        }
    }
}
