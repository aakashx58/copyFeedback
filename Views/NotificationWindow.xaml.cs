using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace CopyFeedback.Views
{
    public partial class NotificationWindow : Window
    {
        public NotificationWindow()
        {
            InitializeComponent();
            this.Loaded += NotificationWindow_Loaded;
        }

        private void NotificationWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PositionWindow();
        }

        private void PositionWindow()
        {
            var desktopWorkingArea = SystemParameters.WorkArea;
            this.Left = desktopWorkingArea.Right - this.Width - 20;
            this.Top = desktopWorkingArea.Bottom - this.Height - 20;
        }

        public void ShowNotification(string message)
        {
            // Reset opacity if it was mid-animation (simplification)
            this.Opacity = 0;
            this.Show();
            
            // Re-position in case resolution changed (optional optimization: move to dedicated handler)
            PositionWindow();

            Storyboard sb = this.Resources["FadeInOut"] as Storyboard;
            sb.Completed += (s, e) => this.Hide();
            sb.Begin();
        }
    }
}
