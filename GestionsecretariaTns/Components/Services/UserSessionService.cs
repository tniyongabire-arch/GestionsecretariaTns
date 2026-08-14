namespace GestionsecretariaTns.Services
{
    public class UserSessionService
    {
        public bool IsLoggedIn { get; private set; }

        public int UserId { get; private set; }

        public string Username { get; private set; } = string.Empty;

        public string FullName { get; private set; } = string.Empty;

        public string Role { get; private set; } = string.Empty;

        public void Login(int userId, string username, string fullName, string role)
        {
            UserId = userId;
            IsLoggedIn = true;
            Username = username;
            FullName = fullName;
            Role = role;
        }

        public void Logout()
        {
            UserId = 0;
            IsLoggedIn = false;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }
    }
}