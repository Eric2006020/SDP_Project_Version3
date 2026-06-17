using System;
using SDP_V3.Models.Entities;

namespace SDP_V3.BLL.State
{
    public static class SessionManager
    {
        public static User CurrentUser { get; private set; }
        public static bool IsLoggedIn => CurrentUser != null;

        // This event tells the MainFrame to redraw itself!
        public static event EventHandler OnLoginStateChanged;

        public static void Login(User user)
        {
            CurrentUser = user;
            OnLoginStateChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void Logout()
        {
            CurrentUser = null;
            OnLoginStateChanged?.Invoke(null, EventArgs.Empty);
        }
    }
}