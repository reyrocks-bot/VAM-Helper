using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace VAMHelper
{
    public partial class MainWindow : Window
    {
        private readonly ChromeWindowManager _manager;
        private List<ChromeWindowInfo> _windows;

        public MainWindow()
        {
            InitializeComponent();
            _manager = new ChromeWindowManager();
            _windows = new List<ChromeWindowInfo>();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshList();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshList();
        }

        private void HideSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = _windows.Where(w => w.IsSelected).ToList();
            PerformAction(() => _manager.HideWindows(selected), $"Hidden {selected.Count} windows");
        }

        private void ShowSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = _windows.Where(w => w.IsSelected).ToList();
            PerformAction(() => _manager.ShowWindows(selected), $"Shown {selected.Count} windows");
        }

        private void HideAll_Click(object sender, RoutedEventArgs e)
        {
            PerformAction(() => _manager.HideWindows(_windows), $"Hidden all {_windows.Count} windows");
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            PerformAction(() => _manager.ShowWindows(_windows), $"Shown all {_windows.Count} windows");
        }

        private void RefreshList()
        {
            try
            {
                _windows = _manager.GetChromeWindows();
                WindowsGrid.ItemsSource = _windows;
                StatusText.Text = $"Found {_windows.Count} Chrome windows";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error refreshing list: {ex.Message}";
            }
        }

        private void PerformAction(Action action, string successMessage)
        {
            try
            {
                action();
                StatusText.Text = successMessage;
                // Optional: Refresh list after action to verify state, 
                // but for Hide/Show we might want to keep the current list state
                // RefreshList(); 
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error: {ex.Message}";
            }
        }
    }
}
