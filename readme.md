# Copy Feedback Utility - Phase 1 Walkthrough

## Overview

A lightweight Windows utility that validates copy actions (Ctrl+C) and provides visual feedback (toast notification).

## Features Implemented

- **Global Keyboard Hook**: Detects `Ctrl+C` across all applications.
- **Clipboard Monitoring**: Verifies if clipboard content contains text functionality.
- **Visual Feedback**: Shows a non-intrusive "Copied!" notification at the bottom right of the screen.
- **System Tray**: Runs silently in the background with a tray icon to Exit.

## How to Run

1. Navigate to the project directory:

   ```powershell
   cd d:\win_copy\CopyFeedback
   ```

2. Build and Run:

   ```powershell
   dotnet run
   ```

   _Note: The application starts silently. Check the System Tray (near the clock) for a generic application icon._

## Verification Steps

1. **Start the App**: Run the command above.
2. **Copy Text**: Open any application (e.g., Notepad, Browser), select some text, and press `Ctrl+C`.
3. **Observe**: A "Copied!" toast notification should fade in at the bottom right of your screen and then fade out.
4. **Exit**: Right-click the application icon in the System Tray and select "Exit".

## Notes

- **Antivirus**: Since this app uses `SetWindowsHookEx` to listen to global keystrokes, some strict antivirus software might flag it. This is expected behavior for keyboard hook applications.
- **Permissions**: No special administrator privileges are required for standard usage.
