using CompetitionCatalogMini1111.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace CompetitionCatalogMini11.Web.Infrastructure
{
    public static class IdentitySeeder
    {
        // Демо акаунт на организатор (само за режим Development)
        public const string DemoOrganizerEmail = "organizer@example.com";
        public const string DemoOrganizerPassword = "organizer123";

        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var roleName in AppRoles.All)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                var result = await roleManager.CreateAsync(new IdentityRole(roleName));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        public static async Task SeedDemoOrganizerAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            var organizer = await userManager.FindByEmailAsync(DemoOrganizerEmail);

            if (organizer is null)
            {
                organizer = new ApplicationUser
                {
                    UserName = DemoOrganizerEmail,
                    Email = DemoOrganizerEmail,
                    EmailConfirmed = true,
                    FullName = "Демо Организатор"
                };

                var result = await userManager.CreateAsync(organizer, DemoOrganizerPassword);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(organizer, AppRoles.Organizer))
            {
                await userManager.AddToRoleAsync(organizer, AppRoles.Organizer);
            }
        }
    }
}
