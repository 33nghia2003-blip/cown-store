using Microsoft.UI.Xaml;
using System.Collections.Generic;

namespace cown
{
    public partial class App : Application
    {
        private Window? m_window;

        public static List<Window> Windows { get; } = new();

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            Windows.Add(m_window);
            m_window.Activate();
        }
    }
}
