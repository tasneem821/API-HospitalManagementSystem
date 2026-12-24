
using API_HospitalManagementSystem.Contexts;
using API_HospitalManagementSystem.Profiles;
using API_HospitalManagementSystem.Reposatiries.Classes;
using API_HospitalManagementSystem.Reposatiries.Interfaces;
using API_HospitalManagementSystem.Services.Classes;
using API_HospitalManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_HospitalManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfiles());
            });
            builder.Services.AddScoped(typeof(IGenericReposatiry<>),typeof(GenericReposatiry<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            var app = builder.Build();
            await app.MigrateAndSeedAsync();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
              
                //app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
