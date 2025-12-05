using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace VAMHelper
{
    public class ChromeWindowManager
    {
        public List<ChromeWindowInfo> GetChromeWindows()
        {
            var list = new List<ChromeWindowInfo>();

            NativeMethods.EnumWindows((hWnd, lParam) =>
            {
                if (NativeMethods.IsWindowVisible(hWnd))
                {
                    NativeMethods.GetWindowThreadProcessId(hWnd, out uint processId);
                    try
                    {
                        using (var process = Process.GetProcessById((int)processId))
                        {
                            if (process.ProcessName.Equals("chrome", StringComparison.OrdinalIgnoreCase))
                            {
                                int length = NativeMethods.GetWindowTextLength(hWnd);
                                if (length > 0)
                                {
                                    StringBuilder sb = new StringBuilder(length + 1);
                                    NativeMethods.GetWindowText(hWnd, sb, sb.Capacity);
                                    string title = sb.ToString();

                                    // Filter out empty titles or known non-window Chrome artifacts if necessary
                                    if (!string.IsNullOrWhiteSpace(title))
                                    {
                                        list.Add(new ChromeWindowInfo
                                        {
                                            Handle = hWnd,
                                            ProcessId = (int)processId,
                                            Title = title
                                        });
                                    }
                                }
                            }
                        }
                    }
                    catch (ArgumentException)
                    {
                        // Process might have exited
                    }
                    catch (Exception)
                    {
                        // Other access errors
                    }
                }
                return true;
            }, IntPtr.Zero);

            return list;
        }

        public void HideWindows(IEnumerable<ChromeWindowInfo> windows)
        {
            foreach (var win in windows)
            {
                // Primary method: SW_HIDE
                NativeMethods.ShowWindow(win.Handle, NativeMethods.SW_HIDE);

                // Secondary safeguard: Modify extended styles to ensure taskbar removal
                int exStyle = NativeMethods.GetWindowLong(win.Handle, NativeMethods.GWL_EXSTYLE);
                
                // Remove AppWindow style, add ToolWindow style
                exStyle &= ~NativeMethods.WS_EX_APPWINDOW;
                exStyle |= NativeMethods.WS_EX_TOOLWINDOW;
                
                NativeMethods.SetWindowLong(win.Handle, NativeMethods.GWL_EXSTYLE, exStyle);
            }
        }

        public void ShowWindows(IEnumerable<ChromeWindowInfo> windows)
        {
            foreach (var win in windows)
            {
                // Restore styles
                int exStyle = NativeMethods.GetWindowLong(win.Handle, NativeMethods.GWL_EXSTYLE);
                
                // Remove ToolWindow style, add AppWindow style
                exStyle &= ~NativeMethods.WS_EX_TOOLWINDOW;
                exStyle |= NativeMethods.WS_EX_APPWINDOW;
                
                NativeMethods.SetWindowLong(win.Handle, NativeMethods.GWL_EXSTYLE, exStyle);

                // Show window
                NativeMethods.ShowWindow(win.Handle, NativeMethods.SW_SHOW);
            }
        }
    }
}
