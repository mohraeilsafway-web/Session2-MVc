using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbcontext, string SeedFilesPath,ILogger logger,CancellationToken ct = default)
        {
            try
            {
                if (!await dbcontext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", SeedFilesPath);
                    if (plans.Count > 0)
                    {
                        dbcontext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count} Plans");
                    }
                }
                if (dbcontext.ChangeTracker.HasChanges())
                    await dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Data Seeding Failed");
            }
         
        }
        private static List<T> LoadDataFromJsonFile<T>(string FileName,string FolderPath)
        {
            var filepath=Path.Combine(FolderPath, FileName);
            if(! File.Exists(filepath))
            {
                throw new FileNotFoundException($"Seed Data file not found :{filepath}");
            }
            var data= File.ReadAllText(filepath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data,options);
        }
    }
}
