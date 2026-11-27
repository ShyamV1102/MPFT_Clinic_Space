using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MPFT_Clinic_Space.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ClinicSpaceDbContext db)
        {
            await SeedLocationsAsync(db);
            await SeedUsersAsync(db); 
        }

        private static async Task SeedLocationsAsync(ClinicSpaceDbContext db)
        {
            if (await db.Regions.AnyAsync())
                return;

            var json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "SeedData", "locations.json"));
            var rows = JsonSerializer.Deserialize<List<LocationSeed>>(json)!;

            var regions = rows
                .GroupBy(r => r.Region)
                .Select(regionGroup => new Region
                {
                    Name = regionGroup.Key,
                    Sites = regionGroup
                        .GroupBy(r => r.Site)
                        .Select(siteGroup => new Site
                        {
                            Name = siteGroup.Key,
                            Buildings = siteGroup
                                .Select(r => new Building { Name = r.Building })
                                .ToList()
                        })
                        .ToList()
                })
                .ToList();

            db.Regions.AddRange(regions);
            await db.SaveChangesAsync();
        }

        private static async Task SeedUsersAsync(ClinicSpaceDbContext db)
        {
            if (await db.Users.AnyAsync())
                return;

            var json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "SeedData", "users.json"));
            var rows = JsonSerializer.Deserialize<List<UserSeed>>(json)!;

            var hasher = new PasswordHasher<User>();

            foreach (var row in rows)
            {
                var user = new User
                {
                    Name = row.Name,
                    Email = row.Email,
                    Role = row.Role, 
                };
                user.PasswordHash = hasher.HashPassword(user, row.Password);
                db.Users.Add(user);
            }

            await db.SaveChangesAsync();
        }
    }

    public record LocationSeed(string Region, string Site, string Building);
    public record UserSeed(string Name, string Email, string Role, string Password);
}
