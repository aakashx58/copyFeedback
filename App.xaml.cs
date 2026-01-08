using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CopyFeedback.Services;
using System;
using System.Threading.Tasks;
using Hardcodet.Wpf.TaskbarNotification;

namespace CopyFeedback
{
    public partial class App : Application
    {
        private IHost _host;
        private IHookService _hookService;
        private IClipboardService _clipboardService;
        private INotificationService _notificationService;

        private TaskbarIcon _notifyIcon;

        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddSingleton<IHookService, KeyboardHookService>();
                    services.AddSingleton<IClipboardService, ClipboardService>();
                    services.AddSingleton<INotificationService, NotificationService>();
                })
                .Build();

            _host.Start();

            _hookService = _host.Services.GetRequiredService<IHookService>();
            _clipboardService = _host.Services.GetRequiredService<IClipboardService>();
            _notificationService = _host.Services.GetRequiredService<INotificationService>();

            _hookService.CopyDetected += OnCopyDetected;
            _hookService.Start();

            // Setup Tray Icon
            _notifyIcon = new TaskbarIcon();
            _notifyIcon.Icon = System.Drawing.SystemIcons.Application;
            _notifyIcon.ToolTipText = "Copy Feedback Utility";
            
            var contextMenu = new System.Windows.Controls.ContextMenu();
            var exitItem = new System.Windows.Controls.MenuItem { Header = "Exit" };
            exitItem.Click += (s, args) => Shutdown();
            contextMenu.Items.Add(exitItem);
            
            _notifyIcon.ContextMenu = contextMenu;
        }

        private async void OnCopyDetected(object sender, EventArgs e)
        {
            // Give the clipboard a moment to update
            await Task.Delay(150);

             Dispatcher.Invoke(() =>
             {
                 if (_clipboardService.ContainsText())
                 {
                     _notificationService.ShowNotification("Copied!");
                 }
             });
        }

        private async void App_OnExit(object sender, ExitEventArgs e)
        {
            _notifyIcon?.Dispose();
            _hookService?.Stop();
            using (_host)
            {
                await _host.StopAsync(TimeSpan.FromSeconds(5));
            }
        }
    }
}
