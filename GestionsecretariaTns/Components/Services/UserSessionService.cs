namespace GestionsecretariaTns.Services
{
    public class UserSessionService
    {
        public bool IsLoggedIn { get; private set; }

        public string Username { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;
        public string Role { get; private set; } = string.Empty;

        public void Login(string username, string fullName, string role)
        {
            IsLoggedIn = true;
            Username = username;
            FullName = fullName;
            Role = role;
        }

        public void Logout()
        {
            IsLoggedIn = false;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }
    }
}