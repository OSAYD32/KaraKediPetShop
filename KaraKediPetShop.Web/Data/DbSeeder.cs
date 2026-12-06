using KaraKediPetShop.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KaraKediPetShop.Web.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // تطبيق أي Migrations معلقة تلقائياً
            await context.Database.MigrateAsync();

            // 1. إنشاء الأدوار الثلاثة المطلوبة
            string[] roleNames = { "Admin", "Veteriner", "Üye" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. إنشاء حساب الأدمن الافتراضي (b241200554@sakarya.edu.tr / sau)
            var adminEmail = "b241200554@sakarya.edu.tr";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Sistem Yöneticisi (Osaid)",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "sau");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. إنشاء عيادة افتراضية إذا لم تكن موجودة
            if (!await context.Clinics.AnyAsync())
            {
                context.Clinics.Add(new Clinic
                {
                    Name = "KaraKedi Veteriner Kliniği",
                    Address = "Serdivan, Sakarya",
                    Phone = "0264 000 00 00",
                    OpeningTime = new TimeSpan(9, 0, 0),
                    ClosingTime = new TimeSpan(19, 0, 0)
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
