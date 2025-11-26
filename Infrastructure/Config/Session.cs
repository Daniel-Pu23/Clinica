using Clinica.Models;

namespace Clinica.Infrastructure.Config
{
    // Simple in-memory session holder for desktop app
    public static class Session
    {
        // Current logged-in user (null when no user logged in)
        public static Usuario? CurrentUser { get; private set; }

        public static void SetCurrentUser(Usuario? user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
