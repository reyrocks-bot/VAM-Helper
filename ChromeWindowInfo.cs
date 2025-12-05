using System;

namespace VAMHelper
{
    public class ChromeWindowInfo
    {
        public IntPtr Handle { get; set; }
        public int ProcessId { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsSelected { get; set; }

        public string HandleHex => $"0x{Handle.ToInt64():X8}";
    }
}
