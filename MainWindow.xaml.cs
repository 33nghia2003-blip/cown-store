using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using cown.Pages;
using cown.Models;
using cown.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace cown
{
    public sealed partial class MainWindow : Window
    {
        private readonly NavigationService _navigationService;
        private readonly List<Models.Application> _allApplications;

        public MainWindow()
        {
            this.InitializeComponent();
            this.Title = "Cowl - App Installer";

            _navigationService = new NavigationService();
            _navigationService.Initialize(ContentFrame);
            _navigationService.NavigationChanged += OnNavigationChanged;

            _allApplications = ApplicationRepository.GetAllApplications();

            // Navigate to home page
            ContentFrame.Navigate(typeof(HomePage));
            NavigationViewControl.SelectedItem = NavigationViewControl.MenuItems[0];
        }

        private void TitleBar_BackRequested(object sender, RoutedEventArgs e)
        {
            if (_navigationService.CanGoBack)
            {
                _navigationService.GoBack();
            }
        }

        private void TitleBar_PaneToggleRequested(object sender, RoutedEventArgs e)
        {
            NavigationViewControl.IsPaneOpen = !NavigationViewControl.IsPaneOpen;
        }

        private void CtrlF_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            SearchBox.Focus(FocusState.Programmatic);
            args.Handled = true;
        }

        private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                var searchTerm = sender.Text.ToLower();

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    sender.ItemsSource = null;
                    return;
                }

                var suggestions = _allApplications
                    .Where(app =>
                        app.Name.ToLower().Contains(searchTerm) ||
                        app.Description.ToLower().Contains(searchTerm) ||
                        app.Publisher.ToLower().Contains(searchTerm))
                    .Take(10)
                    .Select(app => app.Name)
                    .ToList();

                sender.ItemsSource = suggestions;
            }
        }

        private void SearchBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
        {
            var searchTerm = args.QueryText;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return;
            }

            // Navigate to home page and search
            if (ContentFrame.Content is HomePage homePage)
            {
                homePage.SearchApplications(searchTerm);
            }
            else
            {
                _navigationService.Navigate(typeof(HomePage));
                NavigationViewControl.SelectedItem = NavigationViewControl.MenuItems[0];

                // Wait for navigation
                ContentFrame.Navigated += (s, e) =>
                {
                    if (e.Content is HomePage hp)
                    {
                        hp.SearchApplications(searchTerm);
                    }
                };
            }
        }

        private void NavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked)
            {
                _navigationService.Navigate(typeof(SettingsPage));
            }
            else if (args.InvokedItemContainer != null)
            {
                var tag = args.InvokedItemContainer.Tag?.ToString();
                if (!string.IsNullOrEmpty(tag))
                {
                    NavigateToPage(tag);
                }
            }
        }

        private void NavigateToPage(string tag)
        {
            Type? pageType = tag switch
            {
                "Home" => typeof(HomePage),
                "About" => typeof(AboutPage),
                _ => null
            };

            if (pageType != null && _navigationService.CurrentPageType != pageType)
            {
                _navigationService.Navigate(pageType);
            }
        }

        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            OnNavigationChanged(this, EventArgs.Empty);
        }

        private void OnNavigationChanged(object? sender, EventArgs e)
        {
            // Update selected item
            if (_navigationService.CurrentPageType == typeof(SettingsPage))
            {
                NavigationViewControl.SelectedItem = NavigationViewControl.SettingsItem;
            }
            else
            {
                foreach (NavigationViewItem item in NavigationViewControl.MenuItems)
                {
                    var tag = item.Tag?.ToString();
                    if (tag == GetTagFromPageType(_navigationService.CurrentPageType))
                    {
                        NavigationViewControl.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private string GetTagFromPageType(Type? pageType)
        {
            if (pageType == null) return string.Empty;
            return pageType.Name.Replace("Page", "");
        }
    }
}
