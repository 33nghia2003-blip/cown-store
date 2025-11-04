using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace cown.Pages
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            this.InitializeComponent();
        }

        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeComboBox.SelectedIndex == -1)
                return;

            ElementTheme selectedTheme = ThemeComboBox.SelectedIndex switch
            {
                0 => ElementTheme.Light,
                1 => ElementTheme.Dark,
                2 => ElementTheme.Default,
                _ => ElementTheme.Default
            };

            // Get the current window's root element
            if (this.XamlRoot?.Content is FrameworkElement rootElement)
            {
                rootElement.RequestedTheme = selectedTheme;
            }
        }

        private async void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dialog = new ContentDialog
            {
                Title = "Reset Settings",
                Content = "Are you sure you want to reset all settings to their default values?",
                PrimaryButtonText = "Reset",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                // Reset all settings
                ThemeComboBox.SelectedIndex = 0;
                BackdropComboBox.SelectedIndex = 0;
                NotificationsToggle.IsOn = true;
                SoundToggle.IsOn = true;
                BadgeToggle.IsOn = true;
                TelemetryToggle.IsOn = false;
                AutoUpdateToggle.IsOn = true;

                // Show confirmation
                ContentDialog confirmDialog = new ContentDialog
                {
                    Title = "Settings Reset",
                    Content = "All settings have been reset to their default values.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await confirmDialog.ShowAsync();
            }
        }
    }
}
