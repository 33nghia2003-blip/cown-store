# App Logos

Thư mục này chứa logo của các ứng dụng.

## Hướng dẫn thêm logo:

### 1. Tải logo từ trang chủ ứng dụng
Tải logo PNG hoặc SVG từ website chính thức của ứng dụng.

Ví dụ:
- Chrome: https://www.google.com/chrome/static/images/chrome-logo.svg
- Spotify: https://storage.googleapis.com/pr-newsroom-wp/1/2018/11/Spotify_Logo_RGB_Green.png
- VS Code: https://code.visualstudio.com/assets/images/code-stable.png

### 2. Lưu file vào thư mục này
- Đặt tên file theo tên ứng dụng (chữ thường, không dấu cách)
- Ví dụ: `chrome.png`, `spotify.png`, `vscode.png`
- Kích thước đề xuất: 256x256 pixels

### 3. Thêm vào file csproj
Mở `cowl.csproj` và thêm:

```xml
<ItemGroup>
  <Content Include="Assets\AppLogos\chrome.png" />
  <Content Include="Assets\AppLogos\spotify.png" />
  <Content Include="Assets\AppLogos\vscode.png" />
  <!-- Thêm các logo khác -->
</ItemGroup>
```

### 4. Cập nhật ApplicationRepository.cs
Thêm IconPath cho mỗi ứng dụng:

```csharp
new Application
{
    Name = "Google Chrome",
    IconPath = "ms-appx:///Assets/AppLogos/chrome.png",
    // ... các thuộc tính khác
}
```

## Nguồn logo miễn phí:

1. **Trang chính thức của app** - Tốt nhất
2. **simpleicons.org** - SVG icons cho nhiều brands
3. **icons8.com** - Icons miễn phí
4. **flaticon.com** - PNG/SVG icons

## Lưu ý:
- Chỉ sử dụng logo có quyền sử dụng hợp pháp
- Logo nên có nền trong suốt (PNG)
- Tránh logo có bản quyền nghiêm ngặt
