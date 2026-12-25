# YouTube MP3 / MP4

Windows 繁體中文桌面工具，限下載自有或已獲授權的單支影片。

## 建置

在 Windows 64 位元系統，於專案根目錄執行 `build.cmd`。需具備 .NET Framework 4.x 編譯器。

請將下列工具的 Windows 執行檔放入 outputs 資料夾，與 YouTubeTool.exe 放在一起。

- [yt-dlp.exe](https://github.com/yt-dlp/yt-dlp/releases/latest)
- [deno.exe](https://github.com/denoland/deno/releases/latest)
- [ffmpeg.exe 與 ffprobe.exe](https://www.gyan.dev/ffmpeg/builds/)

## 使用

執行 YouTubeTool.exe，貼上影片網址，選擇 MP4（優先選擇 1080p 以下）或 MP3（192 或 320 kbps），確認儲存位置，按「開始下載」。預設存入使用者的 Downloads 資料夾。
