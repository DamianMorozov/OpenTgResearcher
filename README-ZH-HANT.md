<h1 align="center">OpenTgResearcher</h1>

<p align="center">
  <a href="README.md">Русский</a> ·
  <a href="README-ENG.md">English</a> ·
  <a href="README-ZH-HANS.md">简体中文</a> ·
  <a href="README-ZH-HANT.md">繁體中文</a> ·
  <a href="README-ES.md">Español</a>
</p>

<p align="center">
  <strong>您的本機 Telegram 封存</strong><br>
  在一個開源應用程式中存檔訊息和媒體並探索聊天
</p>

<p align="center">
  <a href="https://github.com/DamianMorozov/OpenTgResearcher/releases/latest"><strong>下載</strong></a> ·
  <a href="#telegram-connection">首次啟動</a> ·
  <a href="SCREENSHOTS.md">截圖</a> ·
  <a href="https://t.me/OpenTgResearcher">支援</a>
</p>

<p align="center"><sub>Desktop 用於 Windows · Console 用於命令列 · 本機 SQLite 資料庫</sub></p>

---

## OpenTgResearcher 的作用

該應用程式透過您的 Telegram 帳戶進行連接，並與其可以存取的聊天、群組和頻道一起使用。

- **在本機 SQLite 資料庫中收集訊息**。保存訊息文字和元資料以供瀏覽和分析。
- **將媒體**下載到您選擇的資料夾中。儲存照片、影片、音訊和文檔，並提供過濾器、文件命名和縮圖選項。
- **透過已儲存清單中的 ID、使用者名稱或標題來探索聊天**。瀏覽聊天描述、內容和統計資料。
- **使用有關使用者和聊天成員的可用資訊探索參與者**。將參與者與他們保存的訊息進行配對。
- **從已儲存的位置繼續收集**。跳過已下載的檔案並再次下載零位元組檔案。
- **使用 HTTP、SOCKS5 或 MTProto 透過代理** 連線。 Desktop可以從Telegram Desktop匯入代理並檢查其伺服器是否可達。

OpenTgResearcher 適用於可存取的 Telegram 資料的個人存檔、社群研究和開源情報 (OSINT) 分析。它有兩個版本，用於 Windows 的 Desktop 和用於命令列的 Console。

<p align="center">
  <a href="SCREENSHOTS.md"><img src="Assets/v0.8.1000/OpenTgResearcherDesktop_02_Main.png" alt="OpenTgResearcher Desktop 首頁：設定檔、連線狀態及封存捷徑" width="900"></a>
</p>
<p align="center"><sub>Desktop 0.8.1000 · 示範資料 · <a href="SCREENSHOTS.md">所有螢幕截圖</a></sub></p>

## 文件

| 章節 | 連結 |
| --- | --- |
| **入門** | [英文指南](Docs/GUIDES-ENG.md) · [連接到Telegram](#telegram-connection) · [螢幕截圖](SCREENSHOTS.md) |
| **專案** | [更新日誌](CHANGELOG.md) · [下載統計](RELEASES.md) · [任務清單](TODO.md) |
| **開發** | [開發者指南](README-DEV.md) · [架構](ARCHITECTURE.md) · [許可證](LICENSE.md) |

## 下載

- [所有版本](https://github.com/DamianMorozov/OpenTgResearcher/releases)
- [最新版本](https://github.com/DamianMorozov/OpenTgResearcher/releases/latest)

## GitHub社區

- [GitHub 儲存庫](https://github.com/DamianMorozov/OpenTgResearcher)
- [報告錯誤](https://github.com/DamianMorozov/OpenTgResearcher/issues)
- [討論](https://github.com/DamianMorozov/OpenTgResearcher/discussions)

## 用戶支援

- [OpenTgResearcher Telegram 組](https://t.me/OpenTgResearcher)

## Docker

- [Docker 映像](https://hub.docker.com/repository/docker/damianmorozov/opentgresearcher-console)

## 安裝要求

- 對於不捆綁運行時的構建，請安裝 .NET Runtime 10 和 ASP.NET Core Runtime 10。
- [註冊 Telegram 應用程式](https://my.telegram.org/apps)。
- 儲存 `App configuration` 部分中的 `App api_id` 和 `App api_hash` 值。

## 管理 Desktop 中的代理

如果您需要代理進行連接，請開啟 **代理伺服器** 並依照下列步驟操作。

1. 選擇**建立**，輸入類型、伺服器和端口，然後儲存。如果需要，輸入使用者名稱、密碼或 MTProto 密鑰。
2. 選擇**檢查所有代理**，測試伺服器是否可達。 Telegram 連線可能仍取決於代理程式配置。
3. 右鍵點選代理程式條目並選擇“**套用代理**”。然後在**用戶端連線**頁面連接Telegram。

若要匯入代理，請關閉 Telegram Desktop，輸入其 `tdata` 資料夾的路徑，然後選擇 **從 Telegram 桌面版匯入**。選擇導入後要使用的代理程式。

<a name="telegram-connection"></a>

## 連線至 Telegram 和工作階段檔案

首次登入時，開啟 **用戶端連線**。 **登入精靈**將引導您完成下列步驟。

1. 輸入您從 [my.telegram.org](https://my.telegram.org/apps) 獲得的 API ID 和 API 雜湊值。
2. 輸入您的電話號碼及其國家/地區代碼，然後根據需要選擇代理。
3. 輸入請求的 Telegram 驗證碼，如果啟用了兩步驟驗證，請輸入您的密碼。

使用**連線中心**重新連線。選擇**登入精靈**再次開啟精靈。

**工作階段檔案** 讓您在應用程式啟動時保持登入狀態。將位置設定在 **設定** → **設定檔** 下。如果無法讀取文件，請檢查 API ID、API 雜湊值和所選文件。 **重設工作階段…**確認後刪除工作階段檔案並保留您的連線憑證。重設工作階段後重新登入。

**設定檔** 儲存名稱、資料庫位置和工作階段檔案位置。在 **設定** → **設定檔** 下為不同帳號建立設定檔。在此處或啟動畫面上選擇一個設定檔。切換資料庫或工作階段檔案時應用程式將重新啟動。刪除設定檔會將其檔案保留在磁碟上。必須至少保留一份設定檔。

## Desktop 首頁

**啟動中心**顯示目前設定檔和連線狀態。從這裡您可以連線至 Telegram 並開啟聊天、網路活動、儲存或設定。儲存空間卡片顯示資料庫大小。

**繼續工作** 列出最近開啟的聊天。首次運行指南、應用程式資訊和項目連結位於頁面底部。

## 使用聊天功能

1. 從 **聊天記錄** 頁面開啟聊天。
2. 選擇下載資料夾並配置如何儲存訊息和檔案。
3. 選擇**開始聊天解析**。應用程式在解析開始之前自動儲存聊天設定。

下載的訊息和媒體可在 **內容** 標籤中找到。參與者資訊和統計數據位於相鄰的選項卡中。下載後刷新**內容**即可看到最新結果。

使用 **網路活動** 來追蹤、暫停、恢復或停止解析。您可以同時解析多個聊天記錄。再次解析聊天時，應用程式會重複使用磁碟上已有的檔案並再次下載空檔。

## Desktop 工具列和更新

使用工具列可以：

- 重新整理目前頁面。
- 更改語言或主題。應用程式會立即保存您的選擇。
- 使用眼睛按鈕顯示或隱藏敏感資料。
- 開啟“設定”中的更新部分。

設定提供了 **檢查更新** 和 **檢查預覽版**。該應用程式在安裝預覽版之前會詢問。

已安裝的 Desktop 版本中提供自動更新。下載更新後，應用程式完成目前操作並重新啟動。您可以在與 Telegram 斷開連接時檢查更新。

## 關閉 Desktop

當您關閉應用程式時，它會停止解析所有聊天，並斷開與 Telegram 的連接，並釋放工作階段檔案。您的 Telegram 登入資訊將保留到下次啟動時。

## 關鍵字

OpenTgResearcher、Telegram 檔案、Telegram 下載器、聊天匯出、聊天研究、媒體下載器、SQLite、OSINT

---

## 動畫

<details>
<summary>觀看Desktop啟動動畫</summary>

<p align="center"><img src="Assets/Animations/OpenTgResearcherDesktop_SplashScreen.gif" alt="OpenTgResearcher Desktop 啟動動畫" width="900"></p>

</details>
