using System;
using System.Windows;
using CopyFeedback.Views;

namespace CopyFeedback.Services
{
    public class NotificationService : INotificationService
    {
        private NotificationWindow _window;

        public void ShowNotification(string message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (_window == null)
                {
                    _window = new NotificationWindow();
                }
                
                // Ensure window is loaded if it was closed or not created
                if (!_window.IsLoaded)
                {
                    _window = new NotificationWindow();
                }

                _window.ShowNotification(message);
            });
        }
    }
}
