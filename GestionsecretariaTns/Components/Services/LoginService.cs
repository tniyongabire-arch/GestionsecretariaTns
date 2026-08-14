using GestionsecretariaTns.Data;
using GestionsecretariaTns.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionsecretariaTns.Services
{
    public class LoginService
    {
        private readonly ApplicationDbContext _context;

        public LoginService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Username == username &&
                    u.IsActive);

            if (user == null)
                return null;

            // Vérification simple du mot de passe
            if (user.PasswordHash != password)
                return null;

            return user;
        }
    }
}