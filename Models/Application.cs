using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;

namespace cown.Models
{
    public enum AppCategory
    {
        Browser,
        Media,
        Development,
        Communication,
        Productivity,
        Gaming,
        Utilities,
        Other
    }

    public enum InstallStatus
    {
        NotInstalled,
        Downloading,
        Installing,
        Installed,
        Failed
    }

    public class Application
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string IconGlyph { get; set; } = "\uE946"; // Default icon
        public string IconPath { get; set; } = string.Empty; // Path to local icon (e.g., "ms-appx:///Assets/AppLogos/chrome.png")
        public AppCategory Category { get; set; }
        public string DownloadUrl { get; set; } = string.Empty;
        public string WebsiteUrl { get; set; } = string.Empty;
        public long FileSize { get; set; } // in bytes
        public InstallStatus Status { get; set; } = InstallStatus.NotInstalled;
        public int DownloadProgress { get; set; } = 0;
        public bool IsPopular { get; set; } = false;
        public bool IsRecommended { get; set; } = false;

        public string FileSizeFormatted => FormatFileSize(FileSize);
        
        // Visibility properties for XAML binding
        public Visibility PopularVisibility => IsPopular ? Visibility.Visible : Visibility.Collapsed;
        public Visibility RecommendedVisibility => IsRecommended ? Visibility.Visible : Visibility.Collapsed;
        
        // Check if has custom icon
        public bool HasCustomIcon => !string.IsNullOrEmpty(IconPath);
        public Visibility CustomIconVisibility => HasCustomIcon ? Visibility.Visible : Visibility.Collapsed;
        public Visibility DefaultIconVisibility => HasCustomIcon ? Visibility.Collapsed : Visibility.Visible;
        
        // BitmapImage for Image control
        public BitmapImage? IconImage
        {
            get
            {
                if (string.IsNullOrEmpty(IconPath))
                    return null;
                    
                try
                {
                    return new BitmapImage(new Uri(IconPath));
                }
                catch
                {
                    return null;
                }
            }
        }

        private static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
