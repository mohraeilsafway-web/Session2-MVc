using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagementSystem.DataSeeding
{
    public class IdentityDataSeed
    {
        public static async Task SeedIdentityAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger)
        {
            if (!await roleManager.Roles.AnyAsync())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if (!await userManager.Users.AnyAsync())
            {
                var usersToSeed = new List<(ApplicationUser User, string Role)>
                {
                    (
                        new ApplicationUser
                        {
                            FirstName = "Gym",
                            LastName = "Admin",
                            UserName = "GymAdmin",
                            Email = "admin@gym.com",
                            PhoneNumber = "01000000000"
                        },
                        "SuperAdmin"
                    ),
                    (
                        new ApplicationUser
                        {
                            FirstName = "Front",
                            LastName = "Desk",
                            UserName = "FrontDesk",
                            Email = "desk@gym.com",
                            PhoneNumber = "01100000000"
                        },
                        "Admin"
                    ),
                    (
                        new ApplicationUser
                        {
                            FirstName = "Omar",
                            LastName = "Wael",
                            UserName = "OmarWael",
                            Email = "Omar.Wael.Abdulradi@gmail.com",
                            PhoneNumber = "01500000000"
                        },
                        "Admin"
                    )
                };

                foreach (var (user, role) in usersToSeed)
                {
                    var result = await userManager.CreateAsync(user, "P@ssword1");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, role);
                    }
                    else
                    {
                        var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                        logger.LogError("Failed to seed user {UserName}: {Errors}", user.UserName, errors);
                    }
                }

                logger.LogInformation("Identity Users Seeding Finished");
            }
        }
    }
}