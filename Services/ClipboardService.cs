using System.Windows;
using System.Threading;
using System;

namespace CopyFeedback.Services
{
    public class ClipboardService : IClipboardService
    {
        public string GetText()
        {
            // Clipboard access must be on STA thread, which WPF main thread is.
            // If called from background, we might need Dispatcher.
            // For now assuming we are on UI thread context or checking safely.
            try 
            {
                 if (Clipboard.ContainsText())
                 {
                     return Clipboard.GetText();
                 }
            }
            catch (Exception)
            {
                // Clipboard can be locked by other processes
            }
            return string.Empty;
        }

        public bool ContainsText()
        {
            try
            {
                return Clipboard.ContainsText();
            }
            catch
            {
                return false;
            }
        }
    }
}
