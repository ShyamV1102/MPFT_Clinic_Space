using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MPFT_Clinic_Space.Data;
using MPFT_Clinic_Space.Data.DBClient;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;
using MPFT_Clinic_Space.Services.Services;
using System.Text;
using System.Text.Json.Serialization;

namespace MPFT_Clinic_Space.Server
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddOptions<JwtSettings>().BindConfiguration(JwtSettings.SectionName);
            builder.Services.AddOptions<EmailSettings>().BindConfiguration(EmailSettings.SectionName);

            builder.Services.AddScoped<IAuthDbClient, AuthDbClient>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IClinicSpaceRequestDbClient, ClinicSpaceRequestDbClient>();
            builder.Services.AddScoped<IClinicSpaceRequestService, ClinicSpaceRequestService>();
            builder.Services.AddScoped<ILocationDbClient, LocationDbClient>();
            builder.Services.AddScoped<ILocationService, LocationService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddDbContext<ClinicSpaceDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddProblemDetails();
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            builder.Services.AddControllers()
                .AddJsonOptions(o =>
                    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));            

            builder.Services.AddOpenApi();
            var jwtKey = builder.Configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
                throw new InvalidOperationException("Jwt:Key is missing or too short. See README setup.");
            builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey!)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });


            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ClinicSpaceDbContext>();
                await DbSeeder.SeedAsync(db);
            }

            app.UseExceptionHandler();

            app.UseDefaultFiles();
            app.MapStaticAssets();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.MapFallbackToFile("/index.html");

            app.Run();
        }
    }
}
