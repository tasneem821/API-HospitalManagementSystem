using API_HospitalManagementSystem.Contexts;
using API_HospitalManagementSystem.Data_Seeding;
using Microsoft.EntityFrameworkCore;

namespace API_HospitalManagementSystem
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migration(s)", pending.Count);
                await dbContext.Database.MigrateAsync();
            }

            var contentRootSeedPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
            var baseDirSeedPath = Path.Combine(AppContext.BaseDirectory, "Data Seeding", "Files");

            var seedFolder = Directory.Exists(contentRootSeedPath)
                ? contentRootSeedPath
                : baseDirSeedPath;

            await ClinicDataSeeder.SeedAsync(dbContext, seedFolder, logger);
        }
    }
}
