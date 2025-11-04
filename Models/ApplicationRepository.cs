using System.Collections.Generic;
using System.Linq;

namespace cown.Models
{
    public static class ApplicationRepository
    {
        public static List<Application> GetAllApplications()
        {
            return new List<Application>
            {
                // Browsers
                new Application
                {
                    Name = "Google Chrome",
                    Description = "Fast, secure, and free web browser built for the modern web",
                    Publisher = "Google LLC",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    IconPath = "ms-appx:///Assets/AppLogos/chrome.png",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://dl.google.com/chrome/install/latest/chrome_installer.exe",
                    WebsiteUrl = "https://www.google.com/chrome/",
                    FileSize = 85 * 1024 * 1024, // ~85 MB
                    IsPopular = true,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Mozilla Firefox",
                    Description = "A free and open-source web browser developed by Mozilla Foundation",
                    Publisher = "Mozilla Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    IconPath = "ms-appx:///Assets/AppLogos/firefox.png",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://download.mozilla.org/?product=firefox-latest&os=win64&lang=en-US",
                    WebsiteUrl = "https://www.mozilla.org/firefox/",
                    FileSize = 55 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Microsoft Edge",
                    Description = "The fast and secure browser from Microsoft",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    IconPath = "ms-appx:///Assets/AppLogos/edge.png",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://go.microsoft.com/fwlink/?linkid=2108834&Channel=Stable&language=en",
                    WebsiteUrl = "https://www.microsoft.com/edge/",
                    FileSize = 120 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Brave Browser",
                    Description = "Secure, fast and private web browser with ad blocker",
                    Publisher = "Brave Software",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    IconPath = "ms-appx:///Assets/AppLogos/brave.png",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://laptop-updates.brave.com/latest/winx64",
                    WebsiteUrl = "https://brave.com/",
                    FileSize = 95 * 1024 * 1024
                },
                new Application
                {
                    Name = "Opera",
                    Description = "Fast, secure browser with built-in VPN and ad blocker",
                    Publisher = "Opera Software",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.opera.com/download/get/?partner=www&opsys=Windows",
                    WebsiteUrl = "https://www.opera.com/",
                    FileSize = 100 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Opera GX",
                    Description = "Gaming browser with CPU, RAM and network limiters",
                    Publisher = "Opera Software",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.opera.com/gx",
                    WebsiteUrl = "https://www.opera.com/gx",
                    FileSize = 110 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Vivaldi",
                    Description = "Highly customizable browser for power users",
                    Publisher = "Vivaldi Technologies",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://downloads.vivaldi.com/stable/Vivaldi.7.6.3797.63.x64.exe",
                    WebsiteUrl = "https://vivaldi.com/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Tor Browser",
                    Description = "Anonymous browsing with built-in privacy protection",
                    Publisher = "The Tor Project",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.torproject.org/dist/torbrowser/15.0/tor-browser-windows-x86_64-portable-15.0.exe",
                    WebsiteUrl = "https://www.torproject.org/",
                    FileSize = 80 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Arc Browser",
                    Description = "Modern browser with vertical tabs and spaces",
                    Publisher = "The Browser Company",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://arc.net/",
                    WebsiteUrl = "https://arc.net/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Ungoogled Chromium",
                    Description = "Chromium without Google integration and enhanced privacy",
                    Publisher = "Ungoogled Chromium Contributors",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://github.com/ungoogled-software/ungoogled-chromium-windows/releases/download/141.0.7390.122-1.1/ungoogled-chromium_141.0.7390.122-1.1_installer_x64.exe",
                    WebsiteUrl = "https://github.com/ungoogled-software/ungoogled-chromium",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Firefox Developer Edition",
                    Description = "Firefox browser built for developers",
                    Publisher = "Mozilla Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.mozilla.org/firefox/developer/",
                    WebsiteUrl = "https://www.mozilla.org/firefox/developer/",
                    FileSize = 60 * 1024 * 1024
                },
                new Application
                {
                    Name = "Firefox ESR",
                    Description = "Firefox Extended Support Release for enterprises",
                    Publisher = "Mozilla Foundation",
                    Version = "ESR",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.mozilla.org/firefox/enterprise/",
                    WebsiteUrl = "https://www.mozilla.org/firefox/enterprise/",
                    FileSize = 55 * 1024 * 1024
                },
                new Application
                {
                    Name = "Waterfox",
                    Description = "Privacy-focused Firefox fork",
                    Publisher = "Waterfox Ltd",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.waterfox.net/download/",
                    WebsiteUrl = "https://www.waterfox.net/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "LibreWolf",
                    Description = "Firefox fork focused on privacy, security and freedom",
                    Publisher = "LibreWolf Community",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://librewolf.net/installation/windows/",
                    WebsiteUrl = "https://librewolf.net/",
                    FileSize = 65 * 1024 * 1024
                },
                new Application
                {
                    Name = "Pale Moon",
                    Description = "Open-source Firefox-based browser",
                    Publisher = "Moonchild Productions",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.palemoon.org/download.shtml",
                    WebsiteUrl = "https://www.palemoon.org/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "Basilisk",
                    Description = "Development-focused Firefox fork",
                    Publisher = "Moonchild Productions",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.basilisk-browser.org/download.shtml",
                    WebsiteUrl = "https://www.basilisk-browser.org/",
                    FileSize = 45 * 1024 * 1024
                },
                new Application
                {
                    Name = "Maxthon",
                    Description = "Cloud-powered browser with dual engine",
                    Publisher = "Maxthon International",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.maxthon.com/mx6/",
                    WebsiteUrl = "https://www.maxthon.com/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "Yandex Browser",
                    Description = "Browser with integrated Yandex services",
                    Publisher = "Yandex",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://browser.yandex.com/",
                    WebsiteUrl = "https://browser.yandex.com/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "UC Browser",
                    Description = "Fast download and ad-blocking browser",
                    Publisher = "UCWeb Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.ucweb.com/",
                    WebsiteUrl = "https://www.ucweb.com/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "Slimjet",
                    Description = "Fast, smart and powerful browser based on Chromium",
                    Publisher = "FlashPeak Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.slimjet.com/en/dlpage.php",
                    WebsiteUrl = "https://www.slimjet.com/",
                    FileSize = 75 * 1024 * 1024
                },
                new Application
                {
                    Name = "SRWare Iron",
                    Description = "Privacy-focused Chromium-based browser",
                    Publisher = "SRWare",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.srware.net/iron/",
                    WebsiteUrl = "https://www.srware.net/iron/",
                    FileSize = 65 * 1024 * 1024
                },
                new Application
                {
                    Name = "Comodo Dragon",
                    Description = "Chromium-based browser with enhanced security",
                    Publisher = "Comodo Group",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.comodo.com/home/browsers-toolbars/browser.php",
                    WebsiteUrl = "https://www.comodo.com/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "Epic Privacy Browser",
                    Description = "Privacy browser with built-in VPN",
                    Publisher = "Hidden Reflex",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.epicbrowser.com/",
                    WebsiteUrl = "https://www.epicbrowser.com/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Avast Secure Browser",
                    Description = "Browser with built-in security and privacy features",
                    Publisher = "Avast Software",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.avast.com/secure-browser",
                    WebsiteUrl = "https://www.avast.com/secure-browser",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "AVG Secure Browser",
                    Description = "Privacy and security-focused browser",
                    Publisher = "AVG Technologies",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.avg.com/secure-browser",
                    WebsiteUrl = "https://www.avg.com/secure-browser",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Cent Browser",
                    Description = "Enhanced Chromium with many convenient features",
                    Publisher = "Cent Studio",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.centbrowser.com/",
                    WebsiteUrl = "https://www.centbrowser.com/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "Sleipnir",
                    Description = "Customizable tabbed browser",
                    Publisher = "Fenrir Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.fenrir-inc.com/sleipnir/",
                    WebsiteUrl = "https://www.fenrir-inc.com/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Midori Browser",
                    Description = "Lightweight, fast and free browser",
                    Publisher = "Midori Browser",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://astian.org/midori-browser/download/",
                    WebsiteUrl = "https://astian.org/midori-browser/",
                    FileSize = 35 * 1024 * 1024
                },
                new Application
                {
                    Name = "Min Browser",
                    Description = "Minimal, fast and smart browser",
                    Publisher = "PalmerAL",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://minbrowser.org/",
                    WebsiteUrl = "https://minbrowser.org/",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Polypane",
                    Description = "Browser for developers and designers",
                    Publisher = "Polypane",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://polypane.app/download/",
                    WebsiteUrl = "https://polypane.app/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Blisk",
                    Description = "Developer-oriented browser for web development",
                    Publisher = "Blisk",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://blisk.io/download/",
                    WebsiteUrl = "https://blisk.io/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "Responsively",
                    Description = "Browser for developing responsive web apps",
                    Publisher = "Responsively App",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://responsively.app/download",
                    WebsiteUrl = "https://responsively.app/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Sidekick Browser",
                    Description = "Productivity browser for work",
                    Publisher = "Pushplaylabs",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.meetsidekick.com/download/",
                    WebsiteUrl = "https://www.meetsidekick.com/",
                    FileSize = 110 * 1024 * 1024
                },
                new Application
                {
                    Name = "Wavebox",
                    Description = "Productivity browser for organizing work apps",
                    Publisher = "Wavebox",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://wavebox.io/download/",
                    WebsiteUrl = "https://wavebox.io/",
                    FileSize = 130 * 1024 * 1024
                },
                new Application
                {
                    Name = "Rambox",
                    Description = "Workspace organizer for web applications",
                    Publisher = "Rambox",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://rambox.app/#download",
                    WebsiteUrl = "https://rambox.app/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Shift",
                    Description = "Browser for managing multiple accounts",
                    Publisher = "Redbrick Technologies",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://tryshift.com/download/",
                    WebsiteUrl = "https://tryshift.com/",
                    FileSize = 140 * 1024 * 1024
                },
                new Application
                {
                    Name = "Station",
                    Description = "One app to rule them all",
                    Publisher = "Station",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://getstation.com/download",
                    WebsiteUrl = "https://getstation.com/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Beaker Browser",
                    Description = "Experimental peer-to-peer browser",
                    Publisher = "Blue Link Labs",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://beakerbrowser.com/install/",
                    WebsiteUrl = "https://beakerbrowser.com/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "Safari",
                    Description = "Apple's web browser (via iCloud for Windows)",
                    Publisher = "Apple Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.apple.com/safari/",
                    WebsiteUrl = "https://www.apple.com/safari/",
                    FileSize = 0,
                    IsPopular = true
                },
                new Application
                {
                    Name = "DuckDuckGo Browser",
                    Description = "Privacy browser with built-in tracker blocking",
                    Publisher = "DuckDuckGo",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://duckduckgo.com/windows?origin=funnel_app_website",
                    WebsiteUrl = "https://duckduckgo.com/app",
                    FileSize = 70 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Brave Nightly",
                    Description = "Experimental version of Brave with latest features",
                    Publisher = "Brave Software",
                    Version = "Nightly",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://brave.com/download-nightly/",
                    WebsiteUrl = "https://brave.com/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Firefox Nightly",
                    Description = "Experimental Firefox with cutting-edge features",
                    Publisher = "Mozilla Foundation",
                    Version = "Nightly",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.mozilla.org/firefox/nightly/",
                    WebsiteUrl = "https://www.mozilla.org/firefox/nightly/",
                    FileSize = 60 * 1024 * 1024
                },
                new Application
                {
                    Name = "Chrome Canary",
                    Description = "Bleeding-edge version of Chrome",
                    Publisher = "Google LLC",
                    Version = "Canary",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.google.com/chrome/canary/",
                    WebsiteUrl = "https://www.google.com/chrome/canary/",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Chrome Beta",
                    Description = "Beta version of Chrome with upcoming features",
                    Publisher = "Google LLC",
                    Version = "Beta",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.google.com/chrome/beta/",
                    WebsiteUrl = "https://www.google.com/chrome/beta/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Chrome Dev",
                    Description = "Chrome for developers with experimental features",
                    Publisher = "Google LLC",
                    Version = "Dev",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.google.com/chrome/dev/",
                    WebsiteUrl = "https://www.google.com/chrome/dev/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Edge Beta",
                    Description = "Preview upcoming Edge features",
                    Publisher = "Microsoft Corporation",
                    Version = "Beta",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.microsoft.com/edge/download/insider",
                    WebsiteUrl = "https://www.microsoft.com/edge/",
                    FileSize = 125 * 1024 * 1024
                },
                new Application
                {
                    Name = "Edge Dev",
                    Description = "Microsoft Edge development channel",
                    Publisher = "Microsoft Corporation",
                    Version = "Dev",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.microsoft.com/edge/download/insider",
                    WebsiteUrl = "https://www.microsoft.com/edge/",
                    FileSize = 125 * 1024 * 1024
                },
                new Application
                {
                    Name = "Edge Canary",
                    Description = "Cutting-edge Microsoft Edge builds",
                    Publisher = "Microsoft Corporation",
                    Version = "Canary",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.microsoft.com/edge/download/insider",
                    WebsiteUrl = "https://www.microsoft.com/edge/",
                    FileSize = 125 * 1024 * 1024
                },
                new Application
                {
                    Name = "Floorp",
                    Description = "Customizable Firefox-based browser from Japan",
                    Publisher = "Ablaze",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://floorp.ablaze.one/",
                    WebsiteUrl = "https://floorp.ablaze.one/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "Zen Browser",
                    Description = "Privacy-first Firefox fork",
                    Publisher = "Zen Browser Team",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://zen-browser.app/download",
                    WebsiteUrl = "https://zen-browser.app/",
                    FileSize = 65 * 1024 * 1024
                },
                new Application
                {
                    Name = "Thorium",
                    Description = "Chromium fork focused on speed and security",
                    Publisher = "Alex313031",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://thorium.rocks/",
                    WebsiteUrl = "https://thorium.rocks/",
                    FileSize = 95 * 1024 * 1024
                },
                new Application
                {
                    Name = "Mercury Browser",
                    Description = "Fast and feature-rich browser",
                    Publisher = "iLegendSoft",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://mercury-browser.com/",
                    WebsiteUrl = "https://mercury-browser.com/",
                    FileSize = 60 * 1024 * 1024
                },
                new Application
                {
                    Name = "Ghostery Private Browser",
                    Description = "Browser with built-in ad and tracker blocking",
                    Publisher = "Ghostery",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.ghostery.com/ghostery-ad-blocker/browser-extension",
                    WebsiteUrl = "https://www.ghostery.com/",
                    FileSize = 80 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Iridium Browser",
                    Description = "Privacy-focused Chromium browser",
                    Publisher = "Iridium Browser",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://iridiumbrowser.de/downloads/windows",
                    WebsiteUrl = "https://iridiumbrowser.de/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "Otter Browser",
                    Description = "Browser aiming to recreate classic Opera experience",
                    Publisher = "Otter Browser Team",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://otter-browser.org/download/",
                    WebsiteUrl = "https://otter-browser.org/",
                    FileSize = 45 * 1024 * 1024
                },
                new Application
                {
                    Name = "Falkon",
                    Description = "Lightweight Qt-based browser",
                    Publisher = "KDE",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.falkon.org/download/",
                    WebsiteUrl = "https://www.falkon.org/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "Dot Browser",
                    Description = "Privacy-focused browser with tracker blocking",
                    Publisher = "Dot HQ",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.dothq.co/",
                    WebsiteUrl = "https://www.dothq.co/",
                    FileSize = 75 * 1024 * 1024
                },
                new Application
                {
                    Name = "Ladybird Browser",
                    Description = "Truly independent web browser",
                    Publisher = "SerenityOS",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://ladybird.dev/",
                    WebsiteUrl = "https://ladybird.dev/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Mullvad Browser",
                    Description = "Privacy browser developed with Tor Project",
                    Publisher = "Mullvad VPN",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://mullvad.net/browser",
                    WebsiteUrl = "https://mullvad.net/browser",
                    FileSize = 85 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Orion Browser",
                    Description = "WebKit-based browser for Windows (Beta)",
                    Publisher = "Kagi Inc.",
                    Version = "Beta",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://browser.kagi.com/",
                    WebsiteUrl = "https://browser.kagi.com/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Lunascape",
                    Description = "Browser with three rendering engines",
                    Publisher = "Lunascape Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.lunascape.tv/",
                    WebsiteUrl = "https://www.lunascape.tv/",
                    FileSize = 55 * 1024 * 1024
                },
                new Application
                {
                    Name = "K-Meleon",
                    Description = "Lightweight Windows browser",
                    Publisher = "K-Meleon Project",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "http://kmeleonbrowser.org/download/",
                    WebsiteUrl = "http://kmeleonbrowser.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Naver Whale",
                    Description = "Chromium-based browser from Naver",
                    Publisher = "Naver Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://whale.naver.com/en/download/",
                    WebsiteUrl = "https://whale.naver.com/",
                    FileSize = 110 * 1024 * 1024
                },
                new Application
                {
                    Name = "Kinza Browser",
                    Description = "Japanese Chromium-based browser",
                    Publisher = "Dayz Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.kinza.jp/en/",
                    WebsiteUrl = "https://www.kinza.jp/",
                    FileSize = 75 * 1024 * 1024
                },
                new Application
                {
                    Name = "CocCoc Browser",
                    Description = "Vietnamese Chromium browser",
                    Publisher = "CocCoc",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://coccoc.com/download",
                    WebsiteUrl = "https://coccoc.com/",
                    FileSize = 95 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "360 Secure Browser",
                    Description = "Security-focused browser from Qihoo 360",
                    Publisher = "Qihoo 360",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://browser.360.cn/se/en.html",
                    WebsiteUrl = "https://browser.360.cn/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "QQ Browser",
                    Description = "Fast browser from Tencent",
                    Publisher = "Tencent",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://browser.qq.com/",
                    WebsiteUrl = "https://browser.qq.com/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Sogou Browser",
                    Description = "Browser with AI features",
                    Publisher = "Sogou",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://ie.sogou.com/",
                    WebsiteUrl = "https://ie.sogou.com/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "Baidu Browser",
                    Description = "Browser from Baidu",
                    Publisher = "Baidu",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://liulanqi.baidu.com/",
                    WebsiteUrl = "https://liulanqi.baidu.com/",
                    FileSize = 75 * 1024 * 1024
                },
                new Application
                {
                    Name = "Colibri Browser",
                    Description = "Minimal Chromium-based browser",
                    Publisher = "Colibri",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://colibri.opqr.co/",
                    WebsiteUrl = "https://colibri.opqr.co/",
                    FileSize = 60 * 1024 * 1024
                },
                new Application
                {
                    Name = "UR Browser",
                    Description = "Privacy browser with built-in VPN",
                    Publisher = "AdaptiveBee",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://www.ur-browser.com/en-US",
                    WebsiteUrl = "https://www.ur-browser.com/",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Dissenter Browser",
                    Description = "Free speech browser",
                    Publisher = "Gab",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://dissenter.com/download",
                    WebsiteUrl = "https://dissenter.com/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Cliqz Browser",
                    Description = "Privacy browser with anti-tracking",
                    Publisher = "Cliqz",
                    Version = "Latest",
                    IconGlyph = "\uE774",
                    Category = AppCategory.Browser,
                    DownloadUrl = "https://cliqz.com/en/download",
                    WebsiteUrl = "https://cliqz.com/",
                    FileSize = 75 * 1024 * 1024
                },

                // Media & Entertainment
                new Application
                {
                    Name = "Adobe Creative Cloud",
                    Description = "Hub for all Adobe creative apps",
                    Publisher = "Adobe Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/creative-cloud",
                    WebsiteUrl = "https://www.adobe.com/creativecloud.html",
                    FileSize = 6 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Adobe Photoshop",
                    Description = "Industry-standard image editing software",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/photoshop",
                    WebsiteUrl = "https://www.adobe.com/products/photoshop.html",
                    FileSize = 2500L * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Adobe Illustrator",
                    Description = "Vector graphics and illustration software",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/illustrator",
                    WebsiteUrl = "https://www.adobe.com/products/illustrator.html",
                    FileSize = 2000 * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe Premiere Pro",
                    Description = "Professional video editing software",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/premiere-pro",
                    WebsiteUrl = "https://www.adobe.com/products/premiere.html",
                    FileSize = 2800L * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Adobe After Effects",
                    Description = "Motion graphics and visual effects software",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/aftereffects",
                    WebsiteUrl = "https://www.adobe.com/products/aftereffects.html",
                    FileSize = 2300L * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe Lightroom",
                    Description = "Photo editing and organization software",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/lightroom",
                    WebsiteUrl = "https://www.adobe.com/products/photoshop-lightroom.html",
                    FileSize = 1500 * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe XD",
                    Description = "UX/UI design and collaboration tool",
                    Publisher = "Adobe Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/xd",
                    WebsiteUrl = "https://www.adobe.com/products/xd.html",
                    FileSize = 800 * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe InDesign",
                    Description = "Page design and layout software",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/indesign",
                    WebsiteUrl = "https://www.adobe.com/products/indesign.html",
                    FileSize = 1100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe Audition",
                    Description = "Professional audio editing software",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/audition",
                    WebsiteUrl = "https://www.adobe.com/products/audition.html",
                    FileSize = 700 * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe Animate",
                    Description = "Interactive animation and multimedia authoring",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/animate",
                    WebsiteUrl = "https://www.adobe.com/products/animate.html",
                    FileSize = 1800 * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe Dreamweaver",
                    Description = "Web design and development tool",
                    Publisher = "Adobe Inc.",
                    Version = "2024",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://creativecloud.adobe.com/apps/download/dreamweaver",
                    WebsiteUrl = "https://www.adobe.com/products/dreamweaver.html",
                    FileSize = 900 * 1024 * 1024
                },
                new Application
                {
                    Name = "Spotify",
                    Description = "Digital music service that gives you access to millions of songs",
                    Publisher = "Spotify AB",
                    Version = "Latest",
                    IconGlyph = "\uE8D6",
                    IconPath = "ms-appx:///Assets/AppLogos/spotify.png",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://download.scdn.co/SpotifySetup.exe",
                    WebsiteUrl = "https://www.spotify.com/",
                    FileSize = 1 * 1024 * 1024,
                    IsPopular = true,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "VLC Media Player",
                    Description = "Free and open source cross-platform multimedia player",
                    Publisher = "VideoLAN",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    IconPath = "ms-appx:///Assets/AppLogos/vlc.png",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://get.videolan.org/vlc/last/win64/vlc-win64.exe",
                    WebsiteUrl = "https://www.videolan.org/",
                    FileSize = 40 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "OBS Studio",
                    Description = "Free and open source software for video recording and live streaming",
                    Publisher = "OBS Project",
                    Version = "Latest",
                    IconGlyph = "\uE714",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://cdn-fastly.obsproject.com/downloads/OBS-Studio-Latest-Full-Installer-x64.exe",
                    WebsiteUrl = "https://obsproject.com/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "DaVinci Resolve",
                    Description = "Professional video editing and color grading software",
                    Publisher = "Blackmagic Design",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://www.blackmagicdesign.com/products/davinciresolve/",
                    WebsiteUrl = "https://www.blackmagicdesign.com/products/davinciresolve",
                    FileSize = 3500L * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "GIMP",
                    Description = "Free and open-source image editor",
                    Publisher = "GIMP Team",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://download.gimp.org/pub/gimp/",
                    WebsiteUrl = "https://www.gimp.org/",
                    FileSize = 300 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Inkscape",
                    Description = "Free and open-source vector graphics editor",
                    Publisher = "Inkscape Project",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://inkscape.org/release/",
                    WebsiteUrl = "https://inkscape.org/",
                    FileSize = 250 * 1024 * 1024
                },
                new Application
                {
                    Name = "Blender",
                    Description = "Free and open source 3D creation suite",
                    Publisher = "Blender Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://www.blender.org/download/",
                    WebsiteUrl = "https://www.blender.org/",
                    FileSize = 350 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Audacity",
                    Description = "Free, open source audio editor and recorder",
                    Publisher = "Audacity Team",
                    Version = "Latest",
                    IconGlyph = "\uE8D6",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://www.audacityteam.org/download/",
                    WebsiteUrl = "https://www.audacityteam.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "HandBrake",
                    Description = "Open-source video transcoder",
                    Publisher = "HandBrake Team",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://github.com/HandBrake/HandBrake/releases/latest",
                    WebsiteUrl = "https://handbrake.fr/",
                    FileSize = 20 * 1024 * 1024
                },
                new Application
                {
                    Name = "Krita",
                    Description = "Free and open source digital painting application",
                    Publisher = "Krita Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://krita.org/en/download/krita-desktop/",
                    WebsiteUrl = "https://krita.org/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Paint.NET",
                    Description = "Free image and photo editing software",
                    Publisher = "dotPDN LLC",
                    Version = "Latest",
                    IconGlyph = "\uE8B2",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://www.getpaint.net/download.html",
                    WebsiteUrl = "https://www.getpaint.net/",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "iTunes",
                    Description = "Media player, media library, and mobile device management",
                    Publisher = "Apple Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE8D6",
                    IconPath = "ms-appx:///Assets/AppLogos/itunes.png",
                    Category = AppCategory.Media,
                    DownloadUrl = "https://www.apple.com/itunes/download/win64",
                    WebsiteUrl = "https://www.apple.com/itunes/",
                    FileSize = 260 * 1024 * 1024
                },

                // Development Tools
                new Application
                {
                    Name = "Visual Studio Code",
                    Description = "Free source-code editor made by Microsoft",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/vscode.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://code.visualstudio.com/sha/download?build=stable&os=win32-x64-user",
                    WebsiteUrl = "https://code.visualstudio.com/",
                    FileSize = 90 * 1024 * 1024,
                    IsPopular = true,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Visual Studio 2022 Community",
                    Description = "Full-featured IDE for .NET and C++ developers",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/visualstudio.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://visualstudio.microsoft.com/downloads/",
                    WebsiteUrl = "https://visualstudio.microsoft.com/",
                    FileSize = 3500L * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "IntelliJ IDEA Community",
                    Description = "IDE for Java and Kotlin development",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/idea/download/download-thanks.html?platform=windows&code=IIC",
                    WebsiteUrl = "https://www.jetbrains.com/idea/",
                    FileSize = 900 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "PyCharm Community",
                    Description = "Python IDE for Professional Developers",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/pycharm/download/download-thanks.html?platform=windows&code=PCC",
                    WebsiteUrl = "https://www.jetbrains.com/pycharm/",
                    FileSize = 500 * 1024 * 1024
                },
                new Application
                {
                    Name = "WebStorm",
                    Description = "JavaScript and TypeScript IDE",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/webstorm/download/",
                    WebsiteUrl = "https://www.jetbrains.com/webstorm/",
                    FileSize = 450 * 1024 * 1024
                },
                new Application
                {
                    Name = "Android Studio",
                    Description = "Official IDE for Android development",
                    Publisher = "Google LLC",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://redirector.gvt1.com/edgedl/android/studio/install/latest/android-studio-latest-windows.exe",
                    WebsiteUrl = "https://developer.android.com/studio",
                    FileSize = 1100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Sublime Text",
                    Description = "Sophisticated text editor for code, markup and prose",
                    Publisher = "Sublime HQ",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://download.sublimetext.com/sublime_text_build_latest_x64_setup.exe",
                    WebsiteUrl = "https://www.sublimetext.com/",
                    FileSize = 15 * 1024 * 1024
                },
                new Application
                {
                    Name = "Notepad++",
                    Description = "Free source code editor and Notepad replacement",
                    Publisher = "Don Ho",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/notepadpp.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/notepad-plus-plus/notepad-plus-plus/releases/latest",
                    WebsiteUrl = "https://notepad-plus-plus.org/",
                    FileSize = 4 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Git",
                    Description = "Free and open source distributed version control system",
                    Publisher = "Git Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/git.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/git-for-windows/git/releases/latest/download/Git-Latest-64-bit.exe",
                    WebsiteUrl = "https://git-scm.com/",
                    FileSize = 50 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "GitHub Desktop",
                    Description = "Simple collaboration from your desktop",
                    Publisher = "GitHub",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/github.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://central.github.com/deployments/desktop/desktop/latest/win32",
                    WebsiteUrl = "https://desktop.github.com/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Docker Desktop",
                    Description = "Container development platform",
                    Publisher = "Docker Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/docker.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://desktop.docker.com/win/main/amd64/Docker%20Desktop%20Installer.exe",
                    WebsiteUrl = "https://www.docker.com/products/docker-desktop",
                    FileSize = 550 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Node.js",
                    Description = "JavaScript runtime built on Chrome's V8 JavaScript engine",
                    Publisher = "Node.js Foundation",
                    Version = "LTS",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/nodejs.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://nodejs.org/dist/latest/node-latest-x64.msi",
                    WebsiteUrl = "https://nodejs.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Python",
                    Description = "Programming language that lets you work quickly",
                    Publisher = "Python Software Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    IconPath = "ms-appx:///Assets/AppLogos/python.png",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.python.org/ftp/python/latest/python-latest-amd64.exe",
                    WebsiteUrl = "https://www.python.org/",
                    FileSize = 25 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Java JDK",
                    Description = "Java Development Kit for building Java applications",
                    Publisher = "Oracle Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://download.oracle.com/java/latest/jdk-latest_windows-x64_bin.exe",
                    WebsiteUrl = "https://www.oracle.com/java/technologies/downloads/",
                    FileSize = 170 * 1024 * 1024
                },
                new Application
                {
                    Name = "Go Programming Language",
                    Description = "Build simple, secure, scalable systems with Go",
                    Publisher = "Google LLC",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://go.dev/dl/latest.windows-amd64.msi",
                    WebsiteUrl = "https://go.dev/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Rust",
                    Description = "A language empowering everyone to build reliable and efficient software",
                    Publisher = "Rust Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://static.rust-lang.org/rustup/dist/x86_64-pc-windows-msvc/rustup-init.exe",
                    WebsiteUrl = "https://www.rust-lang.org/",
                    FileSize = 8 * 1024 * 1024
                },
                new Application
                {
                    Name = "PHP",
                    Description = "Popular general-purpose scripting language",
                    Publisher = "The PHP Group",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://windows.php.net/downloads/releases/latest/php-latest-Win32-vs16-x64.zip",
                    WebsiteUrl = "https://www.php.net/",
                    FileSize = 25 * 1024 * 1024
                },
                new Application
                {
                    Name = "Ruby",
                    Description = "Dynamic, open source programming language",
                    Publisher = "Ruby Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/oneclick/rubyinstaller2/releases/latest",
                    WebsiteUrl = "https://www.ruby-lang.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Postman",
                    Description = "API platform for building and using APIs",
                    Publisher = "Postman Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dl.pstmn.io/download/latest/win64",
                    WebsiteUrl = "https://www.postman.com/",
                    FileSize = 200 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Insomnia",
                    Description = "Design and debug APIs like a human, not a robot",
                    Publisher = "Kong Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/Kong/insomnia/releases/latest",
                    WebsiteUrl = "https://insomnia.rest/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "MySQL Workbench",
                    Description = "Visual database design and administration tool",
                    Publisher = "Oracle Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dev.mysql.com/downloads/workbench/",
                    WebsiteUrl = "https://www.mysql.com/products/workbench/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "MongoDB Compass",
                    Description = "GUI for MongoDB",
                    Publisher = "MongoDB Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://downloads.mongodb.com/compass/mongodb-compass-latest-win32-x64.exe",
                    WebsiteUrl = "https://www.mongodb.com/products/compass",
                    FileSize = 130 * 1024 * 1024
                },
                new Application
                {
                    Name = "pgAdmin",
                    Description = "PostgreSQL administration and development platform",
                    Publisher = "PostgreSQL Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://ftp.postgresql.org/pub/pgadmin/pgadmin4/latest/windows/",
                    WebsiteUrl = "https://www.pgadmin.org/",
                    FileSize = 250 * 1024 * 1024
                },
                new Application
                {
                    Name = "FileZilla",
                    Description = "Free FTP solution for file transfers",
                    Publisher = "FileZilla Project",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://download.filezilla-project.org/client/FileZilla_latest_win64-setup.exe",
                    WebsiteUrl = "https://filezilla-project.org/",
                    FileSize = 15 * 1024 * 1024
                },
                new Application
                {
                    Name = "WinSCP",
                    Description = "SFTP and FTP client for Windows",
                    Publisher = "Martin Prikryl",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://winscp.net/download/WinSCP-latest-Setup.exe",
                    WebsiteUrl = "https://winscp.net/",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "PuTTY",
                    Description = "Free SSH and telnet client",
                    Publisher = "Simon Tatham",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://the.earth.li/~sgtatham/putty/latest/w64/putty-64bit-latest-installer.msi",
                    WebsiteUrl = "https://www.putty.org/",
                    FileSize = 3 * 1024 * 1024
                },
                new Application
                {
                    Name = "Eclipse IDE",
                    Description = "IDE for Java and other languages",
                    Publisher = "Eclipse Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.eclipse.org/downloads/",
                    WebsiteUrl = "https://www.eclipse.org/",
                    FileSize = 350 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "NetBeans IDE",
                    Description = "IDE for Java, PHP, C++, and more",
                    Publisher = "Apache Software Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://netbeans.apache.org/download/",
                    WebsiteUrl = "https://netbeans.apache.org/",
                    FileSize = 450 * 1024 * 1024
                },
                new Application
                {
                    Name = "Rider",
                    Description = "Cross-platform .NET IDE by JetBrains",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/rider/download/",
                    WebsiteUrl = "https://www.jetbrains.com/rider/",
                    FileSize = 800 * 1024 * 1024
                },
                new Application
                {
                    Name = "PhpStorm",
                    Description = "PHP IDE by JetBrains",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/phpstorm/download/",
                    WebsiteUrl = "https://www.jetbrains.com/phpstorm/",
                    FileSize = 450 * 1024 * 1024
                },
                new Application
                {
                    Name = "GoLand",
                    Description = "Go IDE by JetBrains",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/go/download/",
                    WebsiteUrl = "https://www.jetbrains.com/go/",
                    FileSize = 500 * 1024 * 1024
                },
                new Application
                {
                    Name = "CLion",
                    Description = "C and C++ IDE by JetBrains",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/clion/download/",
                    WebsiteUrl = "https://www.jetbrains.com/clion/",
                    FileSize = 650 * 1024 * 1024
                },
                new Application
                {
                    Name = "RubyMine",
                    Description = "Ruby and Rails IDE by JetBrains",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/ruby/download/",
                    WebsiteUrl = "https://www.jetbrains.com/ruby/",
                    FileSize = 450 * 1024 * 1024
                },
                new Application
                {
                    Name = "DataGrip",
                    Description = "Database IDE by JetBrains",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/datagrip/download/",
                    WebsiteUrl = "https://www.jetbrains.com/datagrip/",
                    FileSize = 400 * 1024 * 1024
                },
                new Application
                {
                    Name = "Atom",
                    Description = "Hackable text editor for the 21st Century",
                    Publisher = "GitHub",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/atom/atom/releases/latest",
                    WebsiteUrl = "https://atom.io/",
                    FileSize = 250 * 1024 * 1024
                },
                new Application
                {
                    Name = "Brackets",
                    Description = "Modern text editor for web design",
                    Publisher = "Adobe Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "http://brackets.io/",
                    WebsiteUrl = "http://brackets.io/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "Vim for Windows",
                    Description = "Highly configurable text editor",
                    Publisher = "Vim Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/vim/vim-win32-installer/releases/latest",
                    WebsiteUrl = "https://www.vim.org/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "Emacs",
                    Description = "Extensible, customizable text editor",
                    Publisher = "GNU Project",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.gnu.org/software/emacs/download.html",
                    WebsiteUrl = "https://www.gnu.org/software/emacs/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Code::Blocks",
                    Description = "Free C, C++ and Fortran IDE",
                    Publisher = "The Code::Blocks Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.codeblocks.org/downloads/",
                    WebsiteUrl = "https://www.codeblocks.org/",
                    FileSize = 35 * 1024 * 1024
                },
                new Application
                {
                    Name = "Dev-C++",
                    Description = "Free C/C++ IDE",
                    Publisher = "Embarcadero",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.bloodshed.net/devcpp.html",
                    WebsiteUrl = "https://www.bloodshed.net/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Arduino IDE",
                    Description = "Open-source electronics platform",
                    Publisher = "Arduino",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.arduino.cc/en/software",
                    WebsiteUrl = "https://www.arduino.cc/",
                    FileSize = 180 * 1024 * 1024
                },
                new Application
                {
                    Name = "Qt Creator",
                    Description = "Cross-platform C++ IDE",
                    Publisher = "The Qt Company",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.qt.io/download-qt-installer",
                    WebsiteUrl = "https://www.qt.io/",
                    FileSize = 1100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Kotlin",
                    Description = "Modern programming language for JVM",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://kotlinlang.org/docs/command-line.html",
                    WebsiteUrl = "https://kotlinlang.org/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "Scala",
                    Description = "General-purpose programming language",
                    Publisher = "LAMP/EPFL",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.scala-lang.org/download/",
                    WebsiteUrl = "https://www.scala-lang.org/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Swift for Windows",
                    Description = "Powerful and intuitive programming language",
                    Publisher = "Apple Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.swift.org/download/",
                    WebsiteUrl = "https://www.swift.org/",
                    FileSize = 500 * 1024 * 1024
                },
                new Application
                {
                    Name = "Perl",
                    Description = "Highly capable, feature-rich programming language",
                    Publisher = "Perl Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://strawberryperl.com/",
                    WebsiteUrl = "https://www.perl.org/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "R Programming Language",
                    Description = "Statistical computing and graphics",
                    Publisher = "R Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://cran.r-project.org/bin/windows/base/",
                    WebsiteUrl = "https://www.r-project.org/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Julia",
                    Description = "High-performance programming language for technical computing",
                    Publisher = "Julia Computing",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://julialang.org/downloads/",
                    WebsiteUrl = "https://julialang.org/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Dart SDK",
                    Description = "Client-optimized language for apps",
                    Publisher = "Google LLC",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dart.dev/get-dart",
                    WebsiteUrl = "https://dart.dev/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Flutter",
                    Description = "UI toolkit for building natively compiled applications",
                    Publisher = "Google LLC",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://docs.flutter.dev/get-started/install/windows",
                    WebsiteUrl = "https://flutter.dev/",
                    FileSize = 800 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Xamarin",
                    Description = "Cross-platform mobile app development",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dotnet.microsoft.com/apps/xamarin",
                    WebsiteUrl = "https://dotnet.microsoft.com/apps/xamarin",
                    FileSize = 1200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Unity Hub",
                    Description = "Game development platform",
                    Publisher = "Unity Technologies",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://unity.com/download",
                    WebsiteUrl = "https://unity.com/",
                    FileSize = 200 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Unreal Engine",
                    Description = "Game engine and development environment",
                    Publisher = "Epic Games",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.unrealengine.com/download",
                    WebsiteUrl = "https://www.unrealengine.com/",
                    FileSize = 1500 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Godot Engine",
                    Description = "Free and open source game engine",
                    Publisher = "Godot Engine Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://godotengine.org/download",
                    WebsiteUrl = "https://godotengine.org/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "CMake",
                    Description = "Cross-platform build system generator",
                    Publisher = "Kitware",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://cmake.org/download/",
                    WebsiteUrl = "https://cmake.org/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "MinGW-w64",
                    Description = "GNU Compiler Collection for Windows",
                    Publisher = "MinGW-w64 Project",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.mingw-w64.org/downloads/",
                    WebsiteUrl = "https://www.mingw-w64.org/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "Anaconda",
                    Description = "Data science platform with Python and R",
                    Publisher = "Anaconda Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.anaconda.com/download",
                    WebsiteUrl = "https://www.anaconda.com/",
                    FileSize = 600 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Miniconda",
                    Description = "Minimal installer for conda",
                    Publisher = "Anaconda Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://docs.conda.io/en/latest/miniconda.html",
                    WebsiteUrl = "https://docs.conda.io/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "Jupyter Notebook",
                    Description = "Web-based interactive computational environment",
                    Publisher = "Project Jupyter",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://jupyter.org/install",
                    WebsiteUrl = "https://jupyter.org/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Terraform",
                    Description = "Infrastructure as Code software tool",
                    Publisher = "HashiCorp",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.terraform.io/downloads",
                    WebsiteUrl = "https://www.terraform.io/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "Vagrant",
                    Description = "Build and manage virtual machine environments",
                    Publisher = "HashiCorp",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.vagrantup.com/downloads",
                    WebsiteUrl = "https://www.vagrantup.com/",
                    FileSize = 270 * 1024 * 1024
                },
                new Application
                {
                    Name = "Kubernetes",
                    Description = "Container orchestration system",
                    Publisher = "Cloud Native Computing Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://kubernetes.io/docs/tasks/tools/install-kubectl-windows/",
                    WebsiteUrl = "https://kubernetes.io/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Redis",
                    Description = "In-memory data structure store",
                    Publisher = "Redis Ltd.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://redis.io/download",
                    WebsiteUrl = "https://redis.io/",
                    FileSize = 15 * 1024 * 1024
                },
                new Application
                {
                    Name = "Elasticsearch",
                    Description = "Distributed search and analytics engine",
                    Publisher = "Elastic",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.elastic.co/downloads/elasticsearch",
                    WebsiteUrl = "https://www.elastic.co/",
                    FileSize = 350 * 1024 * 1024
                },
                new Application
                {
                    Name = "Apache",
                    Description = "HTTP Server",
                    Publisher = "Apache Software Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://httpd.apache.org/download.cgi",
                    WebsiteUrl = "https://httpd.apache.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Nginx",
                    Description = "HTTP and reverse proxy server",
                    Publisher = "Nginx Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://nginx.org/en/download.html",
                    WebsiteUrl = "https://nginx.org/",
                    FileSize = 2 * 1024 * 1024
                },
                new Application
                {
                    Name = "XAMPP",
                    Description = "Apache distribution with MySQL, PHP and Perl",
                    Publisher = "Apache Friends",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.apachefriends.org/download.html",
                    WebsiteUrl = "https://www.apachefriends.org/",
                    FileSize = 150 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "WAMP Server",
                    Description = "Windows web development environment",
                    Publisher = "WampServer",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.wampserver.com/en/download-wampserver-64bits/",
                    WebsiteUrl = "https://www.wampserver.com/",
                    FileSize = 700 * 1024 * 1024
                },
                new Application
                {
                    Name = "Visual Studio Code Insiders",
                    Description = "Insider build of VS Code with latest features",
                    Publisher = "Microsoft Corporation",
                    Version = "Insiders",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://code.visualstudio.com/insiders/",
                    WebsiteUrl = "https://code.visualstudio.com/insiders/",
                    FileSize = 95 * 1024 * 1024
                },
                new Application
                {
                    Name = "GitKraken",
                    Description = "Legendary Git GUI client",
                    Publisher = "Axosoft",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.gitkraken.com/download",
                    WebsiteUrl = "https://www.gitkraken.com/",
                    FileSize = 150 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "SourceTree",
                    Description = "Free Git GUI for Mac and Windows",
                    Publisher = "Atlassian",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.sourcetreeapp.com/",
                    WebsiteUrl = "https://www.sourcetreeapp.com/",
                    FileSize = 20 * 1024 * 1024
                },
                new Application
                {
                    Name = "TortoiseGit",
                    Description = "Windows Shell Interface to Git",
                    Publisher = "TortoiseGit",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://tortoisegit.org/download/",
                    WebsiteUrl = "https://tortoisegit.org/",
                    FileSize = 20 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "SVN (TortoiseSVN)",
                    Description = "Subversion version control client",
                    Publisher = "TortoiseSVN",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://tortoisesvn.net/downloads.html",
                    WebsiteUrl = "https://tortoisesvn.net/",
                    FileSize = 35 * 1024 * 1024
                },
                new Application
                {
                    Name = "Mercurial",
                    Description = "Distributed version control system",
                    Publisher = "Mercurial",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.mercurial-scm.org/downloads",
                    WebsiteUrl = "https://www.mercurial-scm.org/",
                    FileSize = 25 * 1024 * 1024
                },
                new Application
                {
                    Name = "Beyond Compare",
                    Description = "File and directory comparison tool",
                    Publisher = "Scooter Software",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.scootersoftware.com/download.php",
                    WebsiteUrl = "https://www.scootersoftware.com/",
                    FileSize = 25 * 1024 * 1024
                },
                new Application
                {
                    Name = "WinMerge",
                    Description = "Open source differencing and merging tool",
                    Publisher = "WinMerge",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://winmerge.org/downloads/",
                    WebsiteUrl = "https://winmerge.org/",
                    FileSize = 10 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "DBeaver",
                    Description = "Universal database tool",
                    Publisher = "DBeaver Corp",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dbeaver.io/download/",
                    WebsiteUrl = "https://dbeaver.io/",
                    FileSize = 120 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "HeidiSQL",
                    Description = "Database client for MySQL, MariaDB, PostgreSQL",
                    Publisher = "HeidiSQL",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.heidisql.com/download.php",
                    WebsiteUrl = "https://www.heidisql.com/",
                    FileSize = 15 * 1024 * 1024
                },
                new Application
                {
                    Name = "SQLite Browser",
                    Description = "High quality tool to create, design and edit SQLite databases",
                    Publisher = "DB Browser for SQLite",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://sqlitebrowser.org/dl/",
                    WebsiteUrl = "https://sqlitebrowser.org/",
                    FileSize = 15 * 1024 * 1024
                },
                new Application
                {
                    Name = "Fiddler",
                    Description = "Web debugging proxy",
                    Publisher = "Telerik",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.telerik.com/download/fiddler",
                    WebsiteUrl = "https://www.telerik.com/fiddler",
                    FileSize = 15 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Charles Proxy",
                    Description = "HTTP proxy / HTTP monitor / Reverse Proxy",
                    Publisher = "XK72 Ltd",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.charlesproxy.com/download/",
                    WebsiteUrl = "https://www.charlesproxy.com/",
                    FileSize = 70 * 1024 * 1024
                },
                new Application
                {
                    Name = "Wireshark",
                    Description = "Network protocol analyzer",
                    Publisher = "Wireshark Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.wireshark.org/download.html",
                    WebsiteUrl = "https://www.wireshark.org/",
                    FileSize = 65 * 1024 * 1024
                },
                new Application
                {
                    Name = "Burp Suite Community",
                    Description = "Web vulnerability scanner",
                    Publisher = "PortSwigger",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://portswigger.net/burp/communitydownload",
                    WebsiteUrl = "https://portswigger.net/burp",
                    FileSize = 350 * 1024 * 1024
                },
                new Application
                {
                    Name = "SoapUI",
                    Description = "API testing tool",
                    Publisher = "SmartBear",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.soapui.org/downloads/soapui/",
                    WebsiteUrl = "https://www.soapui.org/",
                    FileSize = 300 * 1024 * 1024
                },
                new Application
                {
                    Name = "HTTPie Desktop",
                    Description = "API testing client for humans",
                    Publisher = "HTTPie",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://httpie.io/desktop",
                    WebsiteUrl = "https://httpie.io/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Swagger Editor",
                    Description = "Design APIs with OpenAPI Specification",
                    Publisher = "SmartBear",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://swagger.io/tools/swagger-editor/",
                    WebsiteUrl = "https://swagger.io/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Redis Desktop Manager",
                    Description = "GUI for Redis databases",
                    Publisher = "Redis Desktop Manager",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://resp.app/",
                    WebsiteUrl = "https://resp.app/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "Robo 3T",
                    Description = "MongoDB GUI",
                    Publisher = "3T Software Labs",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://robomongo.org/download",
                    WebsiteUrl = "https://robomongo.org/",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "TablePlus",
                    Description = "Modern, native database management tool",
                    Publisher = "TablePlus Inc",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://tableplus.com/windows",
                    WebsiteUrl = "https://tableplus.com/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "Terminus",
                    Description = "Modern terminal emulator",
                    Publisher = "Terminus",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/Eugeny/tabby/releases/latest",
                    WebsiteUrl = "https://tabby.sh/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Hyper Terminal",
                    Description = "Electron-based terminal built on web technologies",
                    Publisher = "Vercel",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://hyper.is/#installation",
                    WebsiteUrl = "https://hyper.is/",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Cmder",
                    Description = "Console emulator for Windows",
                    Publisher = "Cmder",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://cmder.app/",
                    WebsiteUrl = "https://cmder.app/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "ConEmu",
                    Description = "Windows console emulator with tabs",
                    Publisher = "ConEmu",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://conemu.github.io/en/Downloads.html",
                    WebsiteUrl = "https://conemu.github.io/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Laragon",
                    Description = "Fast & powerful local development environment",
                    Publisher = "Laragon",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://laragon.org/download/",
                    WebsiteUrl = "https://laragon.org/",
                    FileSize = 180 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Local by Flywheel",
                    Description = "Local WordPress development made simple",
                    Publisher = "WP Engine",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://localwp.com/",
                    WebsiteUrl = "https://localwp.com/",
                    FileSize = 350 * 1024 * 1024
                },
                new Application
                {
                    Name = "Chocolatey",
                    Description = "Package manager for Windows",
                    Publisher = "Chocolatey Software",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://chocolatey.org/install",
                    WebsiteUrl = "https://chocolatey.org/",
                    FileSize = 5 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Scoop",
                    Description = "Command-line installer for Windows",
                    Publisher = "Scoop",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://scoop.sh/",
                    WebsiteUrl = "https://scoop.sh/",
                    FileSize = 1 * 1024 * 1024
                },
                new Application
                {
                    Name = "Winget",
                    Description = "Windows Package Manager",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/microsoft/winget-cli/releases/latest",
                    WebsiteUrl = "https://docs.microsoft.com/windows/package-manager/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "npm",
                    Description = "Node package manager",
                    Publisher = "npm Inc",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.npmjs.com/get-npm",
                    WebsiteUrl = "https://www.npmjs.com/",
                    FileSize = 25 * 1024 * 1024
                },
                new Application
                {
                    Name = "Yarn",
                    Description = "Fast, reliable, and secure dependency management",
                    Publisher = "Yarn Contributors",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://classic.yarnpkg.com/latest.msi",
                    WebsiteUrl = "https://yarnpkg.com/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "pnpm",
                    Description = "Fast, disk space efficient package manager",
                    Publisher = "pnpm",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://pnpm.io/installation",
                    WebsiteUrl = "https://pnpm.io/",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "NuGet Package Manager",
                    Description = ".NET package manager",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.nuget.org/downloads",
                    WebsiteUrl = "https://www.nuget.org/",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "Composer",
                    Description = "Dependency manager for PHP",
                    Publisher = "Composer",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://getcomposer.org/download/",
                    WebsiteUrl = "https://getcomposer.org/",
                    FileSize = 2 * 1024 * 1024
                },
                new Application
                {
                    Name = "pip",
                    Description = "Python package installer",
                    Publisher = "Python Packaging Authority",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://pip.pypa.io/en/stable/installation/",
                    WebsiteUrl = "https://pip.pypa.io/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "RubyGems",
                    Description = "Ruby package manager",
                    Publisher = "Ruby Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://rubygems.org/pages/download",
                    WebsiteUrl = "https://rubygems.org/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "Maven",
                    Description = "Build automation tool for Java projects",
                    Publisher = "Apache Software Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://maven.apache.org/download.cgi",
                    WebsiteUrl = "https://maven.apache.org/",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "Gradle",
                    Description = "Build automation system",
                    Publisher = "Gradle Inc",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://gradle.org/install/",
                    WebsiteUrl = "https://gradle.org/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "Jenkins",
                    Description = "Automation server for CI/CD",
                    Publisher = "Jenkins",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jenkins.io/download/",
                    WebsiteUrl = "https://www.jenkins.io/",
                    FileSize = 90 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Travis CI Desktop",
                    Description = "Continuous integration service",
                    Publisher = "Travis CI",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://travis-ci.org/",
                    WebsiteUrl = "https://travis-ci.org/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "CircleCI",
                    Description = "Continuous integration and delivery platform",
                    Publisher = "CircleCI",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://circleci.com/",
                    WebsiteUrl = "https://circleci.com/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Azure Data Studio",
                    Description = "Modern data tool for SQL Server and Azure",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://aka.ms/azuredatastudio",
                    WebsiteUrl = "https://docs.microsoft.com/sql/azure-data-studio/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "SQL Server Management Studio",
                    Description = "Integrated environment for SQL Server",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://aka.ms/ssmsfullsetup",
                    WebsiteUrl = "https://docs.microsoft.com/sql/ssms/",
                    FileSize = 600 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Figma Desktop",
                    Description = "Collaborative interface design tool",
                    Publisher = "Figma Inc",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.figma.com/downloads/",
                    WebsiteUrl = "https://www.figma.com/",
                    FileSize = 90 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Sketch",
                    Description = "Digital design toolkit",
                    Publisher = "Sketch B.V.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.sketch.com/downloads/windows/",
                    WebsiteUrl = "https://www.sketch.com/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Zeplin",
                    Description = "Design handoff and collaboration",
                    Publisher = "Zeplin Inc",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://zeplin.io/",
                    WebsiteUrl = "https://zeplin.io/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Insomnia Designer",
                    Description = "API design and testing tool",
                    Publisher = "Kong Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://insomnia.rest/download",
                    WebsiteUrl = "https://insomnia.rest/",
                    FileSize = 140 * 1024 * 1024
                },
                new Application
                {
                    Name = "Xcode (via Windows)",
                    Description = "Apple's IDE for iOS/macOS development",
                    Publisher = "Apple Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://developer.apple.com/xcode/",
                    WebsiteUrl = "https://developer.apple.com/xcode/",
                    FileSize = 12000L * 1024 * 1024
                },
                new Application
                {
                    Name = ".NET SDK",
                    Description = ".NET Software Development Kit",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dotnet.microsoft.com/download",
                    WebsiteUrl = "https://dotnet.microsoft.com/",
                    FileSize = 200 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = ".NET Framework",
                    Description = ".NET Framework for Windows",
                    Publisher = "Microsoft Corporation",
                    Version = "4.8",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dotnet.microsoft.com/download/dotnet-framework",
                    WebsiteUrl = "https://dotnet.microsoft.com/",
                    FileSize = 60 * 1024 * 1024
                },
                new Application
                {
                    Name = "Deno",
                    Description = "Modern JavaScript/TypeScript runtime",
                    Publisher = "Deno Land Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://deno.land/",
                    WebsiteUrl = "https://deno.land/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "Bun",
                    Description = "Fast all-in-one JavaScript runtime",
                    Publisher = "Oven",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://bun.sh/",
                    WebsiteUrl = "https://bun.sh/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "Vite",
                    Description = "Next generation frontend tooling",
                    Publisher = "Evan You",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://vitejs.dev/",
                    WebsiteUrl = "https://vitejs.dev/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "Webpack",
                    Description = "Static module bundler for JavaScript",
                    Publisher = "Webpack",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://webpack.js.org/",
                    WebsiteUrl = "https://webpack.js.org/",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "Babel",
                    Description = "JavaScript compiler",
                    Publisher = "Babel",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://babeljs.io/",
                    WebsiteUrl = "https://babeljs.io/",
                    FileSize = 8 * 1024 * 1024
                },
                new Application
                {
                    Name = "ESLint",
                    Description = "Pluggable JavaScript linter",
                    Publisher = "ESLint",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://eslint.org/",
                    WebsiteUrl = "https://eslint.org/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "Prettier",
                    Description = "Opinionated code formatter",
                    Publisher = "Prettier",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://prettier.io/",
                    WebsiteUrl = "https://prettier.io/",
                    FileSize = 3 * 1024 * 1024
                },
                new Application
                {
                    Name = "TypeScript",
                    Description = "Typed superset of JavaScript",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.typescriptlang.org/",
                    WebsiteUrl = "https://www.typescriptlang.org/",
                    FileSize = 40 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "CoffeeScript",
                    Description = "Programming language that compiles to JavaScript",
                    Publisher = "CoffeeScript",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://coffeescript.org/",
                    WebsiteUrl = "https://coffeescript.org/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "Elm",
                    Description = "Functional language for web apps",
                    Publisher = "Elm Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://elm-lang.org/",
                    WebsiteUrl = "https://elm-lang.org/",
                    FileSize = 20 * 1024 * 1024
                },
                new Application
                {
                    Name = "Elixir",
                    Description = "Dynamic, functional language",
                    Publisher = "Elixir Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://elixir-lang.org/install.html",
                    WebsiteUrl = "https://elixir-lang.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Erlang",
                    Description = "Programming language for concurrent systems",
                    Publisher = "Ericsson",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.erlang.org/downloads",
                    WebsiteUrl = "https://www.erlang.org/",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Haskell",
                    Description = "Advanced functional programming language",
                    Publisher = "Haskell Community",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.haskell.org/downloads/",
                    WebsiteUrl = "https://www.haskell.org/",
                    FileSize = 400 * 1024 * 1024
                },
                new Application
                {
                    Name = "Clojure",
                    Description = "Dynamic Lisp dialect for the JVM",
                    Publisher = "Rich Hickey",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://clojure.org/",
                    WebsiteUrl = "https://clojure.org/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "F#",
                    Description = "Functional-first programming language",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://fsharp.org/",
                    WebsiteUrl = "https://fsharp.org/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "Lua",
                    Description = "Powerful, efficient, lightweight scripting language",
                    Publisher = "Lua.org",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.lua.org/download.html",
                    WebsiteUrl = "https://www.lua.org/",
                    FileSize = 2 * 1024 * 1024
                },
                new Application
                {
                    Name = "OCaml",
                    Description = "Industrial-strength programming language",
                    Publisher = "OCaml Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://ocaml.org/install",
                    WebsiteUrl = "https://ocaml.org/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Nim",
                    Description = "Statically typed compiled systems language",
                    Publisher = "Nim Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://nim-lang.org/install.html",
                    WebsiteUrl = "https://nim-lang.org/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Crystal",
                    Description = "Fast as C, slick as Ruby",
                    Publisher = "Crystal Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://crystal-lang.org/install/",
                    WebsiteUrl = "https://crystal-lang.org/",
                    FileSize = 60 * 1024 * 1024
                },
                new Application
                {
                    Name = "Zig",
                    Description = "General-purpose programming language",
                    Publisher = "Zig Software Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://ziglang.org/download/",
                    WebsiteUrl = "https://ziglang.org/",
                    FileSize = 80 * 1024 * 1024
                },
                new Application
                {
                    Name = "V",
                    Description = "Simple, fast, safe, compiled language",
                    Publisher = "V Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://vlang.io/",
                    WebsiteUrl = "https://vlang.io/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "D Programming Language",
                    Description = "Modern systems programming language",
                    Publisher = "D Language Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dlang.org/download.html",
                    WebsiteUrl = "https://dlang.org/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Racket",
                    Description = "General-purpose programming language",
                    Publisher = "Racket Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://racket-lang.org/download/",
                    WebsiteUrl = "https://racket-lang.org/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Groovy",
                    Description = "Powerful, optionally typed dynamic language",
                    Publisher = "Apache Software Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://groovy.apache.org/download.html",
                    WebsiteUrl = "https://groovy.apache.org/",
                    FileSize = 120 * 1024 * 1024
                },
                new Application
                {
                    Name = "COBOL",
                    Description = "Business-oriented programming language",
                    Publisher = "GnuCOBOL",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://gnucobol.sourceforge.io/",
                    WebsiteUrl = "https://gnucobol.sourceforge.io/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Fortran",
                    Description = "General-purpose compiled imperative language",
                    Publisher = "GNU",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://gcc.gnu.org/fortran/",
                    WebsiteUrl = "https://gcc.gnu.org/fortran/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "MATLAB",
                    Description = "Programming platform for engineers and scientists",
                    Publisher = "MathWorks",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.mathworks.com/downloads/",
                    WebsiteUrl = "https://www.mathworks.com/",
                    FileSize = 20000L * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Octave",
                    Description = "Scientific programming language",
                    Publisher = "GNU",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://octave.org/download",
                    WebsiteUrl = "https://octave.org/",
                    FileSize = 300 * 1024 * 1024
                },
                new Application
                {
                    Name = "Scratch Desktop",
                    Description = "Visual programming language for kids",
                    Publisher = "MIT Media Lab",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://scratch.mit.edu/download",
                    WebsiteUrl = "https://scratch.mit.edu/",
                    FileSize = 180 * 1024 * 1024
                },
                new Application
                {
                    Name = "Processing",
                    Description = "Flexible software sketchbook",
                    Publisher = "Processing Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://processing.org/download",
                    WebsiteUrl = "https://processing.org/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "OpenCV",
                    Description = "Computer vision and machine learning library",
                    Publisher = "OpenCV Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://opencv.org/releases/",
                    WebsiteUrl = "https://opencv.org/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "TensorFlow",
                    Description = "Machine learning framework",
                    Publisher = "Google LLC",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.tensorflow.org/install",
                    WebsiteUrl = "https://www.tensorflow.org/",
                    FileSize = 500 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "PyTorch",
                    Description = "Machine learning library",
                    Publisher = "Meta AI",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://pytorch.org/get-started/locally/",
                    WebsiteUrl = "https://pytorch.org/",
                    FileSize = 800 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Keras",
                    Description = "Deep learning API",
                    Publisher = "Keras Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://keras.io/",
                    WebsiteUrl = "https://keras.io/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "scikit-learn",
                    Description = "Machine learning library for Python",
                    Publisher = "scikit-learn developers",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://scikit-learn.org/stable/install.html",
                    WebsiteUrl = "https://scikit-learn.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Selenium WebDriver",
                    Description = "Browser automation framework",
                    Publisher = "Selenium",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.selenium.dev/downloads/",
                    WebsiteUrl = "https://www.selenium.dev/",
                    FileSize = 10 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Cypress",
                    Description = "Fast, easy and reliable testing for anything",
                    Publisher = "Cypress.io",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.cypress.io/",
                    WebsiteUrl = "https://www.cypress.io/",
                    FileSize = 200 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Playwright",
                    Description = "Web testing and automation library",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://playwright.dev/",
                    WebsiteUrl = "https://playwright.dev/",
                    FileSize = 250 * 1024 * 1024
                },
                new Application
                {
                    Name = "Puppeteer",
                    Description = "Node library for controlling Chrome/Chromium",
                    Publisher = "Google LLC",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://pptr.dev/",
                    WebsiteUrl = "https://pptr.dev/",
                    FileSize = 300 * 1024 * 1024
                },
                new Application
                {
                    Name = "Jest",
                    Description = "JavaScript testing framework",
                    Publisher = "Meta",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://jestjs.io/",
                    WebsiteUrl = "https://jestjs.io/",
                    FileSize = 15 * 1024 * 1024
                },
                new Application
                {
                    Name = "Mocha",
                    Description = "JavaScript test framework",
                    Publisher = "OpenJS Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://mochajs.org/",
                    WebsiteUrl = "https://mochajs.org/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "JUnit",
                    Description = "Java testing framework",
                    Publisher = "JUnit Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://junit.org/junit5/",
                    WebsiteUrl = "https://junit.org/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "pytest",
                    Description = "Python testing framework",
                    Publisher = "pytest-dev",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://pytest.org/",
                    WebsiteUrl = "https://pytest.org/",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "RSpec",
                    Description = "Behavior-driven development for Ruby",
                    Publisher = "RSpec Team",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://rspec.info/",
                    WebsiteUrl = "https://rspec.info/",
                    FileSize = 5 * 1024 * 1024
                },
                new Application
                {
                    Name = "Cucumber",
                    Description = "BDD collaboration tool",
                    Publisher = "Cucumber",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://cucumber.io/",
                    WebsiteUrl = "https://cucumber.io/",
                    FileSize = 20 * 1024 * 1024
                },
                new Application
                {
                    Name = "Appium",
                    Description = "Mobile app automation framework",
                    Publisher = "Appium",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://appium.io/",
                    WebsiteUrl = "https://appium.io/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "Katalon Studio",
                    Description = "Automated testing platform",
                    Publisher = "Katalon",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.katalon.com/download/",
                    WebsiteUrl = "https://www.katalon.com/",
                    FileSize = 400 * 1024 * 1024
                },
                new Application
                {
                    Name = "Ranorex Studio",
                    Description = "Test automation tool",
                    Publisher = "Ranorex",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.ranorex.com/free-trial/",
                    WebsiteUrl = "https://www.ranorex.com/",
                    FileSize = 600 * 1024 * 1024
                },
                new Application
                {
                    Name = "SonarQube",
                    Description = "Code quality and security analysis",
                    Publisher = "SonarSource",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.sonarqube.org/downloads/",
                    WebsiteUrl = "https://www.sonarqube.org/",
                    FileSize = 300 * 1024 * 1024
                },
                new Application
                {
                    Name = "SonarLint",
                    Description = "IDE extension for code quality",
                    Publisher = "SonarSource",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.sonarlint.org/",
                    WebsiteUrl = "https://www.sonarlint.org/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "JProfiler",
                    Description = "Java profiler",
                    Publisher = "ej-technologies",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.ej-technologies.com/download/jprofiler/files",
                    WebsiteUrl = "https://www.ej-technologies.com/products/jprofiler/overview.html",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "dotTrace",
                    Description = ".NET performance profiler",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/profiler/download/",
                    WebsiteUrl = "https://www.jetbrains.com/profiler/",
                    FileSize = 300 * 1024 * 1024
                },
                new Application
                {
                    Name = "dotMemory",
                    Description = ".NET memory profiler",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/dotmemory/download/",
                    WebsiteUrl = "https://www.jetbrains.com/dotmemory/",
                    FileSize = 250 * 1024 * 1024
                },
                new Application
                {
                    Name = "ReSharper",
                    Description = "Visual Studio extension for .NET developers",
                    Publisher = "JetBrains",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jetbrains.com/resharper/download/",
                    WebsiteUrl = "https://www.jetbrains.com/resharper/",
                    FileSize = 400 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "CodeRush",
                    Description = "Visual Studio extension for code refactoring",
                    Publisher = "DevExpress",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.devexpress.com/products/coderush/",
                    WebsiteUrl = "https://www.devexpress.com/products/coderush/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "ncdu",
                    Description = "Disk usage analyzer with ncurses interface",
                    Publisher = "ncdu",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://dev.yorhel.nl/ncdu",
                    WebsiteUrl = "https://dev.yorhel.nl/ncdu",
                    FileSize = 2 * 1024 * 1024
                },
                new Application
                {
                    Name = "Tree Size Free",
                    Description = "Disk space manager",
                    Publisher = "JAM Software",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.jam-software.com/treesize_free",
                    WebsiteUrl = "https://www.jam-software.com/treesize_free",
                    FileSize = 8 * 1024 * 1024
                },
                new Application
                {
                    Name = "Dependabot",
                    Description = "Automated dependency updates",
                    Publisher = "GitHub",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://github.com/dependabot",
                    WebsiteUrl = "https://github.com/dependabot",
                    FileSize = 10 * 1024 * 1024
                },
                new Application
                {
                    Name = "Renovate",
                    Description = "Automated dependency updates",
                    Publisher = "Mend.io",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.mend.io/renovate/",
                    WebsiteUrl = "https://www.mend.io/renovate/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Snyk",
                    Description = "Developer security platform",
                    Publisher = "Snyk",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://snyk.io/download/",
                    WebsiteUrl = "https://snyk.io/",
                    FileSize = 100 * 1024 * 1024
                },
                new Application
                {
                    Name = "Nmap",
                    Description = "Network security scanner",
                    Publisher = "Nmap Project",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://nmap.org/download.html",
                    WebsiteUrl = "https://nmap.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "Metasploit Framework",
                    Description = "Penetration testing platform",
                    Publisher = "Rapid7",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.metasploit.com/download",
                    WebsiteUrl = "https://www.metasploit.com/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Kali Linux (WSL)",
                    Description = "Penetration testing distribution",
                    Publisher = "Offensive Security",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.kali.org/get-kali/",
                    WebsiteUrl = "https://www.kali.org/",
                    FileSize = 3000L * 1024 * 1024
                },
                new Application
                {
                    Name = "Ubuntu (WSL)",
                    Description = "Linux distribution for Windows Subsystem for Linux",
                    Publisher = "Canonical",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.microsoft.com/store/productId/9PDXGNCFSCZV",
                    WebsiteUrl = "https://ubuntu.com/wsl",
                    FileSize = 500 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Debian (WSL)",
                    Description = "Debian Linux for WSL",
                    Publisher = "Debian",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.microsoft.com/store/productId/9MSVKQC78PK6",
                    WebsiteUrl = "https://www.debian.org/",
                    FileSize = 400 * 1024 * 1024
                },
                new Application
                {
                    Name = "Alpine Linux (WSL)",
                    Description = "Lightweight Linux distribution",
                    Publisher = "Alpine Linux",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://www.microsoft.com/store/productId/9P804CRF0395",
                    WebsiteUrl = "https://alpinelinux.org/",
                    FileSize = 50 * 1024 * 1024
                },
                new Application
                {
                    Name = "Postman CLI (Newman)",
                    Description = "Command-line collection runner for Postman",
                    Publisher = "Postman Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE943",
                    Category = AppCategory.Development,
                    DownloadUrl = "https://learning.postman.com/docs/running-collections/using-newman-cli/command-line-integration-with-newman/",
                    WebsiteUrl = "https://www.postman.com/",
                    FileSize = 50 * 1024 * 1024
                },

                // Communication
                new Application
                {
                    Name = "Discord",
                    Description = "Free voice, video, and text chat app for gamers",
                    Publisher = "Discord Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE8F2",
                    IconPath = "ms-appx:///Assets/AppLogos/discord.png",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://discord.com/api/downloads/distributions/app/installers/latest?channel=stable&platform=win&arch=x64",
                    WebsiteUrl = "https://discord.com/",
                    FileSize = 95 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Zoom",
                    Description = "Video conferencing and web conferencing service",
                    Publisher = "Zoom Video Communications",
                    Version = "Latest",
                    IconGlyph = "\uE8AA",
                    IconPath = "ms-appx:///Assets/AppLogos/zoom.png",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://zoom.us/client/latest/ZoomInstaller.exe",
                    WebsiteUrl = "https://zoom.us/",
                    FileSize = 45 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Slack",
                    Description = "Business communication platform",
                    Publisher = "Slack Technologies",
                    Version = "Latest",
                    IconGlyph = "\uE8F2",
                    IconPath = "ms-appx:///Assets/AppLogos/slack.png",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://slack.com/ssb/download-win64",
                    WebsiteUrl = "https://slack.com/",
                    FileSize = 110 * 1024 * 1024
                },
                new Application
                {
                    Name = "Microsoft Teams",
                    Description = "Collaboration platform with chat, meetings, and file storage",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE8AA",
                    IconPath = "ms-appx:///Assets/AppLogos/teams.png",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://go.microsoft.com/fwlink/?linkid=2187327&Lmsrc=groupChatMarketingPageWeb&Cmpid=directDownloadWin64&clcid=0x409&culture=en-us&country=us",
                    WebsiteUrl = "https://www.microsoft.com/microsoft-teams/",
                    FileSize = 150 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Skype",
                    Description = "Free calls, messaging, affordable international calling",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE8AA",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://go.skype.com/windows.desktop.download",
                    WebsiteUrl = "https://www.skype.com/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Telegram Desktop",
                    Description = "Fast and secure messaging app",
                    Publisher = "Telegram FZ-LLC",
                    Version = "Latest",
                    IconGlyph = "\uE8F2",
                    IconPath = "ms-appx:///Assets/AppLogos/telegram.png",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://telegram.org/dl/desktop/win64",
                    WebsiteUrl = "https://desktop.telegram.org/",
                    FileSize = 45 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "WhatsApp Desktop",
                    Description = "Simple, secure, reliable messaging",
                    Publisher = "WhatsApp LLC",
                    Version = "Latest",
                    IconGlyph = "\uE8F2",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://web.whatsapp.com/desktop/windows/release/x64/WhatsAppSetup.exe",
                    WebsiteUrl = "https://www.whatsapp.com/download",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "Signal Desktop",
                    Description = "Privacy-focused messaging app",
                    Publisher = "Signal Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE8F2",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://updates.signal.org/desktop/signal-desktop-win-latest.exe",
                    WebsiteUrl = "https://signal.org/",
                    FileSize = 130 * 1024 * 1024
                },
                new Application
                {
                    Name = "Thunderbird",
                    Description = "Free email application that's easy to set up",
                    Publisher = "Mozilla Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE8F2",
                    Category = AppCategory.Communication,
                    DownloadUrl = "https://download.mozilla.org/?product=thunderbird-latest&os=win64&lang=en-US",
                    WebsiteUrl = "https://www.thunderbird.net/",
                    FileSize = 55 * 1024 * 1024
                },

                // Productivity
                new Application
                {
                    Name = "Microsoft Office 365",
                    Description = "Office suite including Word, Excel, PowerPoint",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    IconPath = "ms-appx:///Assets/AppLogos/office365.png",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://www.office.com/",
                    WebsiteUrl = "https://www.office.com/",
                    FileSize = 3000L * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "LibreOffice",
                    Description = "Free and powerful office suite",
                    Publisher = "The Document Foundation",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://download.documentfoundation.org/libreoffice/stable/",
                    WebsiteUrl = "https://www.libreoffice.org/",
                    FileSize = 300 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "7-Zip",
                    Description = "Free and open-source file archiver",
                    Publisher = "Igor Pavlov",
                    Version = "Latest",
                    IconGlyph = "\uE8B7",
                    IconPath = "ms-appx:///Assets/AppLogos/7zip.png",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://www.7-zip.org/a/7z-latest-x64.exe",
                    WebsiteUrl = "https://www.7-zip.org/",
                    FileSize = (long)(1.5 * 1024 * 1024),
                    IsRecommended = true
                },
                new Application
                {
                    Name = "WinRAR",
                    Description = "Powerful archive manager",
                    Publisher = "RARLAB",
                    Version = "Latest",
                    IconGlyph = "\uE8B7",
                    IconPath = "ms-appx:///Assets/AppLogos/winrar.png",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://www.win-rar.com/download.html",
                    WebsiteUrl = "https://www.win-rar.com/",
                    FileSize = 3 * 1024 * 1024
                },
                new Application
                {
                    Name = "Notion",
                    Description = "All-in-one workspace for notes, tasks, wikis, and databases",
                    Publisher = "Notion Labs Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    IconPath = "ms-appx:///Assets/AppLogos/notion.png",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://www.notion.so/desktop/windows/download",
                    WebsiteUrl = "https://www.notion.so/",
                    FileSize = 80 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Obsidian",
                    Description = "Powerful knowledge base on top of local folder of plain text files",
                    Publisher = "Obsidian",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    IconPath = "ms-appx:///Assets/AppLogos/obsidian.png",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://obsidian.md/download",
                    WebsiteUrl = "https://obsidian.md/",
                    FileSize = 100 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "OneNote",
                    Description = "Digital note-taking app from Microsoft",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    IconPath = "ms-appx:///Assets/AppLogos/onenote.png",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://www.microsoft.com/en-us/microsoft-365/onenote/download",
                    WebsiteUrl = "https://www.onenote.com/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Evernote",
                    Description = "Note taking and organization",
                    Publisher = "Evernote Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://evernote.com/download",
                    WebsiteUrl = "https://evernote.com/",
                    FileSize = 150 * 1024 * 1024
                },
                new Application
                {
                    Name = "Todoist",
                    Description = "To-Do list and task manager",
                    Publisher = "Doist",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://todoist.com/downloads/windows",
                    WebsiteUrl = "https://todoist.com/",
                    FileSize = 90 * 1024 * 1024
                },
                new Application
                {
                    Name = "Trello",
                    Description = "Organize anything, together",
                    Publisher = "Atlassian",
                    Version = "Latest",
                    IconGlyph = "\uE70B",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://desktop-downloads.trello.com/win/latest/Trello-Setup.exe",
                    WebsiteUrl = "https://trello.com/",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "Adobe Acrobat Reader",
                    Description = "Free PDF reader and viewer",
                    Publisher = "Adobe Inc.",
                    Version = "Latest",
                    IconGlyph = "\uE8A5",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://ardownload2.adobe.com/pub/adobe/reader/win/AcrobatDC/latest/AcroRdrDC.exe",
                    WebsiteUrl = "https://get.adobe.com/reader/",
                    FileSize = 160 * 1024 * 1024
                },
                new Application
                {
                    Name = "Foxit PDF Reader",
                    Description = "Fast, lightweight PDF reader",
                    Publisher = "Foxit Software",
                    Version = "Latest",
                    IconGlyph = "\uE8A5",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://www.foxit.com/downloads/",
                    WebsiteUrl = "https://www.foxit.com/pdf-reader/",
                    FileSize = 200 * 1024 * 1024
                },
                new Application
                {
                    Name = "Sumatra PDF",
                    Description = "Lightweight free PDF reader",
                    Publisher = "Krzysztof Kowalczyk",
                    Version = "Latest",
                    IconGlyph = "\uE8A5",
                    Category = AppCategory.Productivity,
                    DownloadUrl = "https://www.sumatrapdfreader.org/download-free-pdf-viewer",
                    WebsiteUrl = "https://www.sumatrapdfreader.org/",
                    FileSize = 15 * 1024 * 1024
                },

                // Gaming
                new Application
                {
                    Name = "Steam",
                    Description = "Digital distribution platform for video games",
                    Publisher = "Valve Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE7FC",
                    IconPath = "ms-appx:///Assets/AppLogos/steam.png",
                    Category = AppCategory.Gaming,
                    DownloadUrl = "https://cdn.akamai.steamstatic.com/client/installer/SteamSetup.exe",
                    WebsiteUrl = "https://store.steampowered.com/",
                    FileSize = 2 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "Epic Games Launcher",
                    Description = "Download and play PC Games from Epic Games Store",
                    Publisher = "Epic Games",
                    Version = "Latest",
                    IconGlyph = "\uE7FC",
                    IconPath = "ms-appx:///Assets/AppLogos/epicgames.png",
                    Category = AppCategory.Gaming,
                    DownloadUrl = "https://launcher-public-service-prod06.ol.epicgames.com/launcher/api/installer/download/EpicGamesLauncherInstaller.msi",
                    WebsiteUrl = "https://www.epicgames.com/",
                    FileSize = 65 * 1024 * 1024
                },
                new Application
                {
                    Name = "GOG Galaxy",
                    Description = "Gaming platform from GOG.com",
                    Publisher = "GOG.com",
                    Version = "Latest",
                    IconGlyph = "\uE7FC",
                    Category = AppCategory.Gaming,
                    DownloadUrl = "https://www.gog.com/galaxy",
                    WebsiteUrl = "https://www.gog.com/galaxy",
                    FileSize = 85 * 1024 * 1024
                },
                new Application
                {
                    Name = "EA App",
                    Description = "Electronic Arts gaming platform",
                    Publisher = "Electronic Arts",
                    Version = "Latest",
                    IconGlyph = "\uE7FC",
                    Category = AppCategory.Gaming,
                    DownloadUrl = "https://www.ea.com/ea-app",
                    WebsiteUrl = "https://www.ea.com/ea-app",
                    FileSize = 500 * 1024 * 1024
                },
                new Application
                {
                    Name = "Battle.net",
                    Description = "Blizzard Entertainment gaming platform",
                    Publisher = "Blizzard Entertainment",
                    Version = "Latest",
                    IconGlyph = "\uE7FC",
                    Category = AppCategory.Gaming,
                    DownloadUrl = "https://www.blizzard.com/download/",
                    WebsiteUrl = "https://www.blizzard.com/",
                    FileSize = 8 * 1024 * 1024
                },
                new Application
                {
                    Name = "Ubisoft Connect",
                    Description = "Ubisoft's gaming platform",
                    Publisher = "Ubisoft",
                    Version = "Latest",
                    IconGlyph = "\uE7FC",
                    Category = AppCategory.Gaming,
                    DownloadUrl = "https://ubistatic3-a.akamaihd.net/orbit/launcher_installer/UbisoftConnectInstaller.exe",
                    WebsiteUrl = "https://ubisoftconnect.com/",
                    FileSize = 3 * 1024 * 1024
                },

                // Utilities
                new Application
                {
                    Name = "Everything",
                    Description = "Fast file search utility for Windows",
                    Publisher = "voidtools",
                    Version = "Latest",
                    IconGlyph = "\uE721",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://www.voidtools.com/Everything-1.4.1.1024.x64-Setup.exe",
                    WebsiteUrl = "https://www.voidtools.com/",
                    FileSize = 2 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "Windows Terminal",
                    Description = "Modern terminal application for Windows",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE756",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://github.com/microsoft/terminal/releases/latest",
                    WebsiteUrl = "https://aka.ms/terminal",
                    FileSize = 25 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "PowerToys",
                    Description = "Microsoft PowerToys: Utilities to customize Windows",
                    Publisher = "Microsoft Corporation",
                    Version = "Latest",
                    IconGlyph = "\uE90F",
                    IconPath = "ms-appx:///Assets/AppLogos/powertoys.png",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://github.com/microsoft/PowerToys/releases/latest",
                    WebsiteUrl = "https://github.com/microsoft/PowerToys",
                    FileSize = 200 * 1024 * 1024,
                    IsPopular = true
                },
                new Application
                {
                    Name = "ShareX",
                    Description = "Screen capture, file sharing and productivity tool",
                    Publisher = "ShareX Team",
                    Version = "Latest",
                    IconGlyph = "\uE8B9",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://github.com/ShareX/ShareX/releases/latest",
                    WebsiteUrl = "https://getsharex.com/",
                    FileSize = 10 * 1024 * 1024,
                    IsRecommended = true
                },
                new Application
                {
                    Name = "qBittorrent",
                    Description = "Free and reliable BitTorrent client",
                    Publisher = "qBittorrent Project",
                    Version = "Latest",
                    IconGlyph = "\uE896",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://www.qbittorrent.org/download.php",
                    WebsiteUrl = "https://www.qbittorrent.org/",
                    FileSize = 30 * 1024 * 1024
                },
                new Application
                {
                    Name = "CCleaner",
                    Description = "System optimization and privacy tool",
                    Publisher = "Piriform",
                    Version = "Latest",
                    IconGlyph = "\uE8E6",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://www.ccleaner.com/ccleaner/download",
                    WebsiteUrl = "https://www.ccleaner.com/",
                    FileSize = 40 * 1024 * 1024
                },
                new Application
                {
                    Name = "TeamViewer",
                    Description = "Remote access and support software",
                    Publisher = "TeamViewer",
                    Version = "Latest",
                    IconGlyph = "\uE8AA",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://download.teamviewer.com/download/TeamViewer_Setup_x64.exe",
                    WebsiteUrl = "https://www.teamviewer.com/",
                    FileSize = 25 * 1024 * 1024
                },
                new Application
                {
                    Name = "AnyDesk",
                    Description = "Fast remote desktop software",
                    Publisher = "AnyDesk Software",
                    Version = "Latest",
                    IconGlyph = "\uE8AA",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://download.anydesk.com/AnyDesk.exe",
                    WebsiteUrl = "https://anydesk.com/",
                    FileSize = 4 * 1024 * 1024
                },
                new Application
                {
                    Name = "Greenshot",
                    Description = "Free screenshot tool",
                    Publisher = "Greenshot",
                    Version = "Latest",
                    IconGlyph = "\uE8B9",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://github.com/greenshot/greenshot/releases/latest",
                    WebsiteUrl = "https://getgreenshot.org/",
                    FileSize = 2 * 1024 * 1024
                },
                new Application
                {
                    Name = "CPU-Z",
                    Description = "System information software",
                    Publisher = "CPUID",
                    Version = "Latest",
                    IconGlyph = "\uE950",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://www.cpuid.com/softwares/cpu-z.html",
                    WebsiteUrl = "https://www.cpuid.com/",
                    FileSize = 2 * 1024 * 1024
                },
                new Application
                {
                    Name = "GPU-Z",
                    Description = "Graphics card information utility",
                    Publisher = "TechPowerUp",
                    Version = "Latest",
                    IconGlyph = "\uE950",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://www.techpowerup.com/download/techpowerup-gpu-z/",
                    WebsiteUrl = "https://www.techpowerup.com/gpuz/",
                    FileSize = 8 * 1024 * 1024
                },
                new Application
                {
                    Name = "HWMonitor",
                    Description = "Hardware monitoring program",
                    Publisher = "CPUID",
                    Version = "Latest",
                    IconGlyph = "\uE950",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://www.cpuid.com/softwares/hwmonitor.html",
                    WebsiteUrl = "https://www.cpuid.com/",
                    FileSize = 2 * 1024 * 1024
                },
                new Application
                {
                    Name = "Rufus",
                    Description = "Create bootable USB drives",
                    Publisher = "Pete Batard",
                    Version = "Latest",
                    IconGlyph = "\uE88E",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://github.com/pbatard/rufus/releases/latest",
                    WebsiteUrl = "https://rufus.ie/",
                    FileSize = 1 * 1024 * 1024
                },
                new Application
                {
                    Name = "Etcher",
                    Description = "Flash OS images to SD cards and USB drives",
                    Publisher = "Balena",
                    Version = "Latest",
                    IconGlyph = "\uE88E",
                    Category = AppCategory.Utilities,
                    DownloadUrl = "https://www.balena.io/etcher",
                    WebsiteUrl = "https://www.balena.io/etcher",
                    FileSize = 140 * 1024 * 1024
                }
            };
        }

        public static List<Application> GetPopularApplications()
        {
            return GetAllApplications().Where(app => app.IsPopular).ToList();
        }

        public static List<Application> GetRecommendedApplications()
        {
            return GetAllApplications().Where(app => app.IsRecommended).ToList();
        }

        public static List<Application> GetApplicationsByCategory(AppCategory category)
        {
            return GetAllApplications().Where(app => app.Category == category).ToList();
        }
    }
}
