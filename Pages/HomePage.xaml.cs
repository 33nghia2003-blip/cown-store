using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using cown.Models;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace cown.Pages
{
    public sealed partial class HomePage : Page, INotifyPropertyChanged
    {
        private List<Models.Application> allApplications;
        private string totalAppsText = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string TotalAppsText
        {
            get => totalAppsText;
            set
            {
                totalAppsText = value;
                OnPropertyChanged();
            }
        }

        public HomePage()
        {
            this.InitializeComponent();
            allApplications = ApplicationRepository.GetAllApplications();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAllApps();
        }

        private void LoadAllApps()
        {
            AppsGridView.ItemsSource = allApplications;
            TotalAppsText = $"{allApplications.Count} applications available";
        }

        private void FilterAll_Click(object sender, RoutedEventArgs e)
        {
            AppsGridView.ItemsSource = allApplications;
            TotalAppsText = $"{allApplications.Count} applications available";
            CategoryComboBox.SelectedIndex = 0;
        }

        private void FilterPopular_Click(object sender, RoutedEventArgs e)
        {
            var popularApps = ApplicationRepository.GetPopularApplications();
            AppsGridView.ItemsSource = popularApps;
            TotalAppsText = $"{popularApps.Count} popular applications";
            CategoryComboBox.SelectedIndex = 0;
        }

        private void FilterRecommended_Click(object sender, RoutedEventArgs e)
        {
            var recommendedApps = ApplicationRepository.GetRecommendedApplications();
            AppsGridView.ItemsSource = recommendedApps;
            TotalAppsText = $"{recommendedApps.Count} recommended applications";
            CategoryComboBox.SelectedIndex = 0;
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CategoryComboBox.SelectedIndex == 0 || CategoryComboBox.SelectedIndex == -1)
            {
                LoadAllApps();
                return;
            }

            var categoryName = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (Enum.TryParse<AppCategory>(categoryName, out var category))
            {
                var filteredApps = ApplicationRepository.GetApplicationsByCategory(category);
                AppsGridView.ItemsSource = filteredApps;
                TotalAppsText = $"{filteredApps.Count} {categoryName} applications";
            }
        }

        private async void InstallButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Models.Application app)
            {
                await ShowInstallDialog(app);
            }
        }

        private async Task ShowInstallDialog(Models.Application app)
        {
            ContentDialog dialog = new ContentDialog
            {
                Title = $"Install {app.Name}",
                Content = CreateDialogContent(app),
                PrimaryButtonText = "Download",
                SecondaryButtonText = "Visit Website",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                await DownloadApplication(app);
            }
            else if (result == ContentDialogResult.Secondary)
            {
                OpenWebsite(app.WebsiteUrl);
            }
        }

        private StackPanel CreateDialogContent(Models.Application app)
        {
            var content = new StackPanel { Spacing = 12 };

            content.Children.Add(new TextBlock
            {
                Text = app.Description,
                TextWrapping = TextWrapping.Wrap
            });

            content.Children.Add(new TextBlock
            {
                Text = $"Publisher: {app.Publisher}",
                Foreground = (Microsoft.UI.Xaml.Media.Brush)Microsoft.UI.Xaml.Application.Current.Resources["TextFillColorSecondaryBrush"]
            });

            content.Children.Add(new TextBlock
            {
                Text = $"Size: {app.FileSizeFormatted}",
                Foreground = (Microsoft.UI.Xaml.Media.Brush)Microsoft.UI.Xaml.Application.Current.Resources["TextFillColorSecondaryBrush"]
            });

            content.Children.Add(new TextBlock
            {
                Text = $"Category: {app.Category}",
                Foreground = (Microsoft.UI.Xaml.Media.Brush)Microsoft.UI.Xaml.Application.Current.Resources["TextFillColorSecondaryBrush"]
            });

            return content;
        }

        private async Task DownloadApplication(Models.Application app)
        {
            var progressDialog = new ContentDialog
            {
                Title = $"Downloading {app.Name}",
                Content = "Please wait while the installer is being downloaded...",
                CloseButtonText = "Cancel",
                XamlRoot = this.XamlRoot
            };

            var dialogTask = progressDialog.ShowAsync();

            try
            {
                // Open download URL in browser
                OpenWebsite(app.DownloadUrl);

                await Task.Delay(1000);
                progressDialog.Hide();

                var successDialog = new ContentDialog
                {
                    Title = "Download Started",
                    Content = $"The download for {app.Name} has been initiated in your default browser.\n\nPlease check your Downloads folder for the installer file.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await successDialog.ShowAsync();
            }
            catch (Exception ex)
            {
                progressDialog.Hide();

                var errorDialog = new ContentDialog
                {
                    Title = "Error",
                    Content = $"Failed to start download: {ex.Message}",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await errorDialog.ShowAsync();
            }
        }

        private void OpenWebsite(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to open URL: {ex.Message}");
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void SearchApplications(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadAllApps();
                return;
            }

            searchTerm = searchTerm.ToLower();
            var searchResults = allApplications
                .Where(app =>
                    app.Name.ToLower().Contains(searchTerm) ||
                    app.Description.ToLower().Contains(searchTerm) ||
                    app.Publisher.ToLower().Contains(searchTerm) ||
                    app.Category.ToString().ToLower().Contains(searchTerm))
                .ToList();

            AppsGridView.ItemsSource = searchResults;
            TotalAppsText = $"{searchResults.Count} applications found for '{searchTerm}'";
            CategoryComboBox.SelectedIndex = 0;
        }
    }
}
