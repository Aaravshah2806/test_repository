using NikeCloneApp.Models;

namespace NikeCloneApp.Utils
{
    public static class Session
    {
        // Tracks the currently authenticated user in-memory
        public static User? CurrentUser { get; private set; }

        public static bool IsAuthenticated => CurrentUser != null;
        public static bool IsAdmin => IsAuthenticated && CurrentUser!.Role == "Admin";

        public static void SignIn(User user)
        {
            CurrentUser = user;
        }

        public static void SignOut()
        {
            CurrentUser = null;
        }
    }
}
