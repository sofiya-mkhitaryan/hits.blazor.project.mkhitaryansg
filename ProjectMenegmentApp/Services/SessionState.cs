using ProjectMenegmentApp.Data;

namespace ProjectMenegmentApp.Services
{
    public class SessionState
    {
        public ApplicationUser? CurrentUser { get; private set; }
        public bool IsAuthenticated => CurrentUser != null;

        public event Action? OnChange;

        public void SetUser(ApplicationUser? user)
        {
            CurrentUser = user;
            NotifyStateChanged();
        }

        public void Logout()
        {
            CurrentUser = null;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}