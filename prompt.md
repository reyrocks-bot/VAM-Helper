You are an expert Windows developer specialized in C#, .NET, WinAPI, and desktop GUI applications.

I want you to create a small Windows GUI "helper program" that will support my existing automation system.

The application name is: **"VAM Helper"**

Its main purpose is:

> Detect running Google Chrome windows, show them in a GUI list, and allow me to hide or show them (all at once or individually) so they can be controlled as part of an automation system.

---

### 1. Technology & project setup

- Language: **C#**
- Framework: **.NET 8** (or latest LTS)
- Application type: **Desktop GUI**, you can choose:
  - **WPF** (preferred)  
  or
  - **WinForms** if you think it is more appropriate and faster to implement

- Target OS: **Windows 10 and Windows 11**, 64-bit

The executable should be called: `VAM Helper.exe`

---

### 2. Main features

The app should have a simple GUI with these elements:

1. A main window titled: **"VAM Helper"**

2. A main list that shows all **top-level Google Chrome windows** currently running. For each item, show at least:
   - A checkbox to select the window
   - Window title
   - Process ID (PID)
   - Window handle (displayed as hex string, e.g. `0x00123456`)

3. Buttons for actions:

   - **Refresh**
     - Re-scan the system and reload the list of Chrome windows.

   - **Hide Selected**
     - Hide only the Chrome windows that are currently checked in the list.
     - Hidden windows must:
       - Not appear on the Windows taskbar.
       - Preferably also be invisible from the screen.
       - The underlying Chrome processes must continue running.

   - **Show Selected**
     - Show only the Chrome windows that are currently checked in the list.
     - Windows should:
       - Become visible again.
       - Reappear on the taskbar.

   - **Hide All**
     - Hide all Chrome windows currently in the list.

   - **Show All**
     - Show all Chrome windows currently in the list.

4. Status bar or status label:
   - Show messages like:
     - `Found X Chrome windows`
     - `Hidden Y windows`
     - `Shown Z windows`
     - Any errors or important notes

---

### 3. Chrome window detection

Implement a robust way to detect Chrome windows:

- Use P/Invoke to call WinAPI from `user32.dll` and other necessary DLLs.

- Enumerate all top-level windows using `EnumWindows`.

- For each window:
  - Check if it is visible.
  - Use `GetWindowThreadProcessId` to obtain its PID.
  - Use `Process.GetProcessById(pid)` in C# to confirm the executable name is `chrome.exe`.
  - Get the window title using `GetWindowText`.

Only include windows that:
- Belong to `chrome.exe`
- Are considered top-level browser windows (not tooltips, not invisible helper windows)

---

### 4. Show / hide behavior

Implement show/hide using WinAPI:

- Use `ShowWindow` or `ShowWindowAsync` with:
  - `SW_HIDE` to hide
  - `SW_SHOW` or `SW_RESTORE` to show

You may also use `GetWindowLong` and `SetWindowLong` to adjust extended window styles if needed. The minimum requirement is:

- When hidden:
  - The window must no longer appear in the taskbar.
  - It should not be visible on the screen.

- When shown:
  - The window should be restored to a normal visible state and appear again on the taskbar.

If needed, you can store some minimal metadata in memory while the app is open, but you do not need to persist state between app runs.

---

### 5. Code structure

Organize the code cleanly in multiple classes:

1. `NativeMethods` (or similar)
   - Contains all P/Invoke declarations for:
     - `EnumWindows`
     - `GetWindowText`
     - `GetWindowThreadProcessId`
     - `ShowWindow` / `ShowWindowAsync`
     - `GetWindowLong` / `SetWindowLong`
     - Any other required WinAPI functions

2. `ChromeWindowInfo`
   - A C# class or record that holds:
     - `IntPtr Handle`
     - `int ProcessId`
     - `string Title`
     - Any computed properties needed for binding to the UI

3. `ChromeWindowManager`
   - Static or instance class that:
     - Enumerates Chrome windows
     - Returns a list of `ChromeWindowInfo`
     - Provides methods:
       - `HideWindows(IEnumerable<ChromeWindowInfo>)`
       - `ShowWindows(IEnumerable<ChromeWindowInfo>)`

4. UI layer:
   - Main form or main window (e.g. `MainWindow` for WPF or `MainForm` for WinForms)
   - Handles:
     - Binding the list of windows to the UI
     - Button click events
     - Updating status text

Follow idiomatic C# naming conventions and keep the code easy to read and maintain.

---

### 6. UX specifics

- On startup:
  - Automatically perform an initial scan of Chrome windows and fill the list.

- When the user clicks **Refresh**:
  - Clear and reload the list from scratch.

- If no Chrome windows are found:
  - Show a friendly message in the status area such as `No Chrome windows detected`.

- If an operation fails:
  - Show a short error message in the status area.
  - Optionally log technical details to console or Debug output, but keep the UI message simple.

---

### 7. Error handling

- Handle edge cases gracefully:
  - Window disappears between detection and operation.
  - Access denied scenarios.
  - No Chrome processes running.

- The app should not crash on normal user actions.
- Use try/catch where necessary, and show understandable error messages in the status area.

---

### 8. Build and usage instructions

At the end of your response, include a short section explaining:

1. How to create the project from the command line:
   - For example:
     - `dotnet new wpf -n VAMHelper`
     or
     - `dotnet new winforms -n VAMHelper`

2. Where to place each code file you provide.

3. How to build:
   - e.g. `dotnet build -c Release`

4. Where the final `VAM Helper.exe` will be located.

---

### 9. Output format

In your response:

1. First, provide the **complete C# source code** for the project, with all necessary files:
   - Main project file (`.csproj`)
   - Code-behind files
   - XAML (if using WPF) or Designer code setup (if using WinForms)
   - The `NativeMethods`, `ChromeWindowInfo`, and `ChromeWindowManager` classes

2. Then provide a **clear, step-by-step guide** on:
   - Creating the project
   - Adding the files
   - Building and running the application

Write everything in clear English.