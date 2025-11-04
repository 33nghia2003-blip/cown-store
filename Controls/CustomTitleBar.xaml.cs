using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Windows.Graphics;
using Windows.UI;
using WinRT.Interop;

namespace cown.Controls
{
    public sealed partial class CustomTitleBar : UserControl
    {
        private Window? _window;
        private AppWindow? _appWindow;

        public CustomTitleBar()
        {
            this.InitializeComponent();
        }

        // Dependency Properties
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(CustomTitleBar),
                new PropertyMetadata(string.Empty, OnTitleChanged));

        public static readonly DependencyProperty IconSourceProperty =
            DependencyProperty.Register(nameof(IconSource), typeof(string), typeof(CustomTitleBar),
                new PropertyMetadata(string.Empty, OnIconSourceChanged));

        public static readonly DependencyProperty IsBackButtonVisibleProperty =
            DependencyProperty.Register(nameof(IsBackButtonVisible), typeof(bool), typeof(CustomTitleBar),
                new PropertyMetadata(false, OnIsBackButtonVisibleChanged));

        public static readonly DependencyProperty IsPaneButtonVisibleProperty =
            DependencyProperty.Register(nameof(IsPaneButtonVisible), typeof(bool), typeof(CustomTitleBar),
                new PropertyMetadata(true, OnIsPaneButtonVisibleChanged));

        public static readonly DependencyProperty TitleBarContentProperty =
            DependencyProperty.Register(nameof(TitleBarContent), typeof(object), typeof(CustomTitleBar),
                new PropertyMetadata(null, OnTitleBarContentChanged));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public string IconSource
        {
            get => (string)GetValue(IconSourceProperty);
            set => SetValue(IconSourceProperty, value);
        }

        public bool IsBackButtonVisible
        {
            get => (bool)GetValue(IsBackButtonVisibleProperty);
            set => SetValue(IsBackButtonVisibleProperty, value);
        }

        public bool IsPaneButtonVisible
        {
            get => (bool)GetValue(IsPaneButtonVisibleProperty);
            set => SetValue(IsPaneButtonVisibleProperty, value);
        }

        public object TitleBarContent
        {
            get => GetValue(TitleBarContentProperty);
            set => SetValue(TitleBarContentProperty, value);
        }

        // Events
        public event EventHandler<RoutedEventArgs>? BackRequested;
        public event EventHandler<RoutedEventArgs>? PaneToggleRequested;

        private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CustomTitleBar titleBar)
            {
                titleBar.TitleText.Text = e.NewValue as string ?? string.Empty;
            }
        }

        private static void OnIconSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CustomTitleBar titleBar && e.NewValue is string iconPath && !string.IsNullOrEmpty(iconPath))
            {
                try
                {
                    titleBar.IconImage.Source = new BitmapImage(new Uri($"ms-appx:///{iconPath}"));
                    titleBar.IconHolder.Visibility = Visibility.Visible;
                }
                catch
                {
                    titleBar.IconHolder.Visibility = Visibility.Collapsed;
                }
            }
            else if (d is CustomTitleBar tb)
            {
                tb.IconHolder.Visibility = Visibility.Collapsed;
            }
        }

        private static void OnIsBackButtonVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CustomTitleBar titleBar)
            {
                titleBar.BackButton.Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private static void OnIsPaneButtonVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CustomTitleBar titleBar)
            {
                titleBar.PaneButton.Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private static void OnTitleBarContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CustomTitleBar titleBar)
            {
                titleBar.ContentPresenter.Content = e.NewValue;
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _window = GetWindowForElement(this);
            if (_window != null)
            {
                _appWindow = GetAppWindowForWindow(_window);
                SetupTitleBar();
                _window.Activated += Window_Activated;
            }
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateDragRegion();
        }

        private void OnBackButtonClick(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, e);
        }

        private void OnPaneButtonClick(object sender, RoutedEventArgs e)
        {
            PaneToggleRequested?.Invoke(this, e);
        }

        private void SetupTitleBar()
        {
            if (_window == null || _appWindow == null) return;

            _window.ExtendsContentIntoTitleBar = true;
            _window.SetTitleBar(this);

            var titleBar = _appWindow.TitleBar;
            titleBar.ButtonBackgroundColor = Colors.Transparent;
            titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            titleBar.ButtonHoverBackgroundColor = Color.FromArgb(20, 255, 255, 255);
            titleBar.ButtonPressedBackgroundColor = Color.FromArgb(30, 255, 255, 255);

            UpdateDragRegion();
        }

        private void Window_Activated(object sender, WindowActivatedEventArgs args)
        {
            if (args.WindowActivationState == WindowActivationState.Deactivated)
            {
                TitleText.Foreground = new SolidColorBrush(Microsoft.UI.Colors.Gray);
            }
            else
            {
                TitleText.Foreground = (SolidColorBrush)Application.Current.Resources["TextFillColorPrimaryBrush"];
            }
        }

        private void UpdateDragRegion()
        {
            if (_appWindow == null || LeftDragRegion == null || RightDragRegion == null) return;

            try
            {
                var scale = GetScaleAdjustment();
                var rects = new List<RectInt32>();

                var leftRect = GetScaledRect(LeftDragRegion, scale);
                if (leftRect.Width > 0 && leftRect.Height > 0)
                {
                    rects.Add(leftRect);
                }

                var rightRect = GetScaledRect(RightDragRegion, scale);
                if (rightRect.Width > 0 && rightRect.Height > 0)
                {
                    rects.Add(rightRect);
                }

                if (rects.Count > 0)
                {
                    _appWindow.TitleBar.SetDragRectangles(rects.ToArray());
                }
            }
            catch
            {
                // Ignore errors during drag region update
            }
        }

        private RectInt32 GetScaledRect(FrameworkElement element, double scale)
        {
            var transform = element.TransformToVisual(null);
            var bounds = transform.TransformBounds(new Windows.Foundation.Rect(0, 0, element.ActualWidth, element.ActualHeight));

            return new RectInt32(
                (int)Math.Round(bounds.X * scale),
                (int)Math.Round(bounds.Y * scale),
                (int)Math.Round(bounds.Width * scale),
                (int)Math.Round(bounds.Height * scale)
            );
        }

        private double GetScaleAdjustment()
        {
            if (_window == null || _appWindow == null) return 1.0;

            try
            {
                var windowHandle = WindowNative.GetWindowHandle(_window);
                var windowId = Win32Interop.GetWindowIdFromWindow(windowHandle);
                var displayArea = DisplayArea.GetFromWindowId(windowId, DisplayAreaFallback.Nearest);
                if (displayArea != null)
                {
                    var hMonitor = Win32Interop.GetMonitorFromDisplayId(displayArea.DisplayId);
                    int result = GetDpiForMonitor(hMonitor, Monitor_DPI_Type.MDT_Default, out uint dpiX, out uint _);
                    if (result == 0)
                    {
                        return (double)dpiX / 96.0;
                    }
                }
            }
            catch
            {
                // Ignore and return default
            }
            return 1.0;
        }

        private static Window? GetWindowForElement(UIElement element)
        {
            if (element.XamlRoot?.Content == null) return null;

            foreach (Window window in App.Windows)
            {
                if (window.Content?.XamlRoot == element.XamlRoot)
                {
                    return window;
                }
            }
            return null;
        }

        private static AppWindow? GetAppWindowForWindow(Window window)
        {
            try
            {
                var windowHandle = WindowNative.GetWindowHandle(window);
                var windowId = Win32Interop.GetWindowIdFromWindow(windowHandle);
                return AppWindow.GetFromWindowId(windowId);
            }
            catch
            {
                return null;
            }
        }

        [DllImport("Shcore.dll", SetLastError = true)]
        private static extern int GetDpiForMonitor(IntPtr hmonitor, Monitor_DPI_Type dpiType, out uint dpiX, out uint dpiY);

        private enum Monitor_DPI_Type
        {
            MDT_Effective_DPI = 0,
            MDT_Angular_DPI = 1,
            MDT_Raw_DPI = 2,
            MDT_Default = MDT_Effective_DPI
        }
    }
}
