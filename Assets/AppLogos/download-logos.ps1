# Script tải logo tự động cho các ứng dụng phổ biến
# Chạy: .\download-logos.ps1

Write-Host "Tải logo ứng dụng..." -ForegroundColor Green

# Danh sách logo từ icons8 (miễn phí cho personal use)
$logos = @{
    "chrome.png" = "https://img.icons8.com/color/256/chrome.png"
    "firefox.png" = "https://img.icons8.com/color/256/firefox.png"
    "edge.png" = "https://img.icons8.com/color/256/ms-edge-new.png"
    "brave.png" = "https://img.icons8.com/color/256/brave-web-browser.png"
    
    "spotify.png" = "https://img.icons8.com/color/256/spotify.png"
    "vlc.png" = "https://img.icons8.com/color/256/vlc.png"
    "itunes.png" = "https://img.icons8.com/color/256/itunes.png"
    
    "vscode.png" = "https://img.icons8.com/color/256/visual-studio-code-2019.png"
    "visualstudio.png" = "https://img.icons8.com/color/256/visual-studio.png"
    "git.png" = "https://img.icons8.com/color/256/git.png"
    "github.png" = "https://img.icons8.com/color/256/github.png"
    "docker.png" = "https://img.icons8.com/color/256/docker.png"
    "nodejs.png" = "https://img.icons8.com/color/256/nodejs.png"
    "python.png" = "https://img.icons8.com/color/256/python.png"
    
    "discord.png" = "https://img.icons8.com/color/256/discord-logo.png"
    "slack.png" = "https://img.icons8.com/color/256/slack-new.png"
    "zoom.png" = "https://img.icons8.com/color/256/zoom.png"
    "teams.png" = "https://img.icons8.com/color/256/microsoft-teams.png"
    "telegram.png" = "https://img.icons8.com/color/256/telegram-app.png"
    
    "office365.png" = "https://img.icons8.com/color/256/microsoft-365.png"
    "notion.png" = "https://img.icons8.com/color/256/notion.png"
    "obsidian.png" = "https://img.icons8.com/color/256/obsidian.png"
    "onenote.png" = "https://img.icons8.com/color/256/onenote.png"
    
    "steam.png" = "https://img.icons8.com/color/256/steam.png"
    "epicgames.png" = "https://img.icons8.com/color/256/epic-games.png"
    
    "7zip.png" = "https://img.icons8.com/color/256/7zip.png"
    "winrar.png" = "https://img.icons8.com/color/256/winrar.png"
    "notepadpp.png" = "https://img.icons8.com/color/256/notepad-plus-plus.png"
    "powertoys.png" = "https://img.icons8.com/color/256/microsoft.png"
}

$currentPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$downloaded = 0
$failed = 0

foreach ($logo in $logos.GetEnumerator()) {
    $filename = $logo.Key
    $url = $logo.Value
    $outputPath = Join-Path $currentPath $filename
    
    if (Test-Path $outputPath) {
        Write-Host "⏭️  Đã có: $filename" -ForegroundColor Yellow
        continue
    }
    
    try {
        Write-Host "⬇️  Tải: $filename..." -NoNewline
        Invoke-WebRequest -Uri $url -OutFile $outputPath -ErrorAction Stop
        Write-Host " ✅" -ForegroundColor Green
        $downloaded++
    }
    catch {
        Write-Host " ❌ Lỗi: $($_.Exception.Message)" -ForegroundColor Red
        $failed++
    }
    
    Start-Sleep -Milliseconds 500
}

Write-Host "`n📊 Kết quả:" -ForegroundColor Cyan
Write-Host "   ✅ Tải thành công: $downloaded" -ForegroundColor Green
Write-Host "   ❌ Thất bại: $failed" -ForegroundColor Red

Write-Host "`n⚠️  Lưu ý:" -ForegroundColor Yellow
Write-Host "   - Logo từ icons8.com (miễn phí cho personal use)"
Write-Host "   - Cần thêm vào cowl.csproj và ApplicationRepository.cs"
Write-Host "   - Xem README.md để biết thêm chi tiết"
