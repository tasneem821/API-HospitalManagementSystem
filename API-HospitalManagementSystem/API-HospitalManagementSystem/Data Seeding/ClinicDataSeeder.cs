using API_HospitalManagementSystem.Contexts;
using API_HospitalManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace API_HospitalManagementSystem.Data_Seeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext,string filePath,ILogger logger,CancellationToken ct = default)
        {
            if(!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filePath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation("Seeded : {Count} clinics", clinics.Count);
            }

            if (dbContext.ChangeTracker.HasChanges())
            {
                await dbContext.SaveChangesAsync(ct);
            }
        }

        private static List<T> LoadFromJson<T>(string folder,string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path)) throw new FileNotFoundException($"File is not found in this path : {path}");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
