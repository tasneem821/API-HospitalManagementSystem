using API_HospitalManagementSystem.Contexts;
using API_HospitalManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace API_HospitalManagementSystem.Data_Seeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(
                    ClinicDbContext dbContext,
                    string filePath,
                    ILogger logger,
                    CancellationToken ct = default)
        {
            if (!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filePath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                await dbContext.SaveChangesAsync(ct);
                logger.LogInformation("Seeded : {Count} clinics", clinics.Count);
            }

            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var clinicLookup = await dbContext.Clinics
                    .AsNoTracking()
                    .ToDictionaryAsync(c => c.Name, c => c.Id, ct);

                var doctorSeeds = LoadFromJson<DoctorSeedDto>(filePath, "doctors.json");
                var doctors = new List<Doctor>();

                foreach (var seed in doctorSeeds)
                {
                    if (!clinicLookup.TryGetValue(seed.ClinicName, out var clinicId))
                    {
                        logger.LogWarning(
                            "Skipping doctor {DoctorEmail}: clinic '{ClinicName}' not found.",
                            seed.Email,
                            seed.ClinicName);
                        continue;
                    }

                    doctors.Add(new Doctor
                    {
                        FullName = seed.FullName,
                        Email = seed.Email,
                        Phone = seed.Phone,
                        Title = seed.Title,
                        YearsOfExperience = seed.YearsOfExperience,
                        ClinicId = clinicId
                    });
                }

                if (doctors.Count > 0)
                {
                    dbContext.Doctors.AddRange(doctors);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("Seeded : {Count} doctors", doctors.Count);
                }
            }
        }

        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"File is not found in this path : {path}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
