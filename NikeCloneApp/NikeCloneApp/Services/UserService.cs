using System.Linq;
using NikeCloneApp.Data;
using NikeCloneApp.Models;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Services
{
    public class UserService
    {
        public User? Authenticate(string email, string password)
        {
            using var db = new NikeDbContext();
            var normalized = (email ?? string.Empty).Trim().ToLower();
            var user = db.Users.FirstOrDefault(u => u.Email.ToLower() == normalized);
            if (user == null) return null;
            return PasswordHasher.VerifyPassword(password, user.PasswordHash) ? user : null;
        }

        public User? Register(string email, string password, bool isAdmin = false)
        {
            using var db = new NikeDbContext();
            var normalized = (email ?? string.Empty).Trim().ToLower();
            if (db.Users.Any(u => u.Email.ToLower() == normalized))
            {
                return null; // already exists
            }
            var created = new User
            {
                Email = normalized,
                PasswordHash = PasswordHasher.HashPassword(password),
                Role = isAdmin ? "Admin" : "User"
            };
            db.Users.Add(created);
            db.SaveChanges();
            return created;
        }
    }
}
