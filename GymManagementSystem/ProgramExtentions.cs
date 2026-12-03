using GymManagementSystem.contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await dbcontext.Database.GetAppliedMigrationsAsync()).ToList();
            if(pendingMigrations.Count > 0 )
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} Pending Migrations");
                await dbcontext.Database.MigrateAsync();
            }

            var seedpath =  Path.Combine( app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbcontext, seedpath, logger);

        }
    }
}
