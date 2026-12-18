using System.Security.Cryptography;
using System.Text;
using BookNest.DatabaseContext;
using BookNest.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services
{
    // For a new installation: creates the first Admin from the FirstAdmin settings.
    // Does nothing when the settings are absent or an Admin already exists.
    public static class FirstAdminSetup
    {
        public static void Run(IServiceProvider services, IConfiguration configuration)
        {
            var username = configuration["FirstAdmin:Username"];
            var password = configuration["FirstAdmin:Password"];
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password) || password.Length < 6)
                return;

            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // a new database has no roles yet; this order gives them the ids the sign-up form uses
            if (!db.RoleMasters.Any())
            {
                foreach (var name in new[] { "Student", "Faculty", "Librarian", "Admin" })
                {
                    db.RoleMasters.Add(new RoleMaster { Name = name, Description = name });
                    db.SaveChanges();
                }
            }

            var adminRole = db.RoleMasters.Single(r => r.Name == "Admin");
            if (db.users.Any(u => u.Fk_RoleId == adminRole.RoleId || u.Username == username))
                return;

            using var hmac = new HMACSHA512();
            db.users.Add(new User
            {
                Username = username,
                Firstname = "System",
                Lastname = "Admin",
                Email = configuration["FirstAdmin:Email"] ?? string.Empty,
                Fk_RoleId = adminRole.RoleId,
                PasswordSalt = hmac.Key,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password))
            });
            db.SaveChanges();
        }
    }
}
