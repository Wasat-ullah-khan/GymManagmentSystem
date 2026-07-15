using GymManagementSystem.Models;

namespace GymManagementSystem.Utilities
{
    /// <summary>
    /// Maintains the currently authenticated user for the lifetime
    /// of the application session.  Centralises all session state so
    /// that any window or service can read the logged-in user without
    /// passing it through constructors.
    /// </summary>
    public static class SessionManager
    {
        // ---------------------------------------------------------------
        // Current User
        // ---------------------------------------------------------------
        /// <summary>
        /// The user who is currently logged in.
        /// <c>null</c> means no one is authenticated.
        /// </summary>
        public static UserModel? CurrentUser { get; private set; }

        // ---------------------------------------------------------------
        // IsLoggedIn
        // ---------------------------------------------------------------
        /// <summary>
        /// <c>true</c> when a user has been successfully authenticated.
        /// </summary>
        public static bool IsLoggedIn => CurrentUser != null;

        // ---------------------------------------------------------------
        // Login
        // ---------------------------------------------------------------
        /// <summary>
        /// Stores the authenticated user in the session.
        /// Called after a successful login validation.
        /// </summary>
        /// <param name="user">The authenticated <see cref="UserModel"/>.</param>
        public static void Login(UserModel user)
        {
            CurrentUser = user
                ?? throw new ArgumentNullException(nameof(user),
                       "Cannot store a null user in the session.");
        }

        // ---------------------------------------------------------------
        // Logout
        // ---------------------------------------------------------------
        /// <summary>
        /// Clears the session.
        /// Called when the user clicks Logout or the application exits.
        /// </summary>
        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
