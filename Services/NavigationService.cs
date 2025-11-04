using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;

namespace cown.Services
{
    public class NavigationService
    {
        private Frame? _frame;
        private readonly Stack<Type> _navigationStack = new();

        public event EventHandler? NavigationChanged;

        public void Initialize(Frame frame)
        {
            _frame = frame;
            _frame.Navigated += OnNavigated;
        }

        public bool Navigate(Type pageType, object? parameter = null)
        {
            if (_frame == null) return false;

            var result = _frame.Navigate(pageType, parameter);
            if (result)
            {
                _navigationStack.Push(pageType);
                NavigationChanged?.Invoke(this, EventArgs.Empty);
            }
            return result;
        }

        public bool CanGoBack => _frame?.CanGoBack ?? false;

        public void GoBack()
        {
            if (_frame?.CanGoBack == true)
            {
                _frame.GoBack();
                if (_navigationStack.Count > 0)
                {
                    _navigationStack.Pop();
                }
                NavigationChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public Type? CurrentPageType => _frame?.CurrentSourcePageType;

        private void OnNavigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            NavigationChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
