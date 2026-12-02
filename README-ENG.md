<h1 align="center">OpenTgResearcher</h1>

<p align="center">
  <a href="README.md">Русский</a> ·
  <a href="README-ENG.md">English</a> ·
  <a href="README-ZH-HANS.md">简体中文</a> ·
  <a href="README-ZH-HANT.md">繁體中文</a> ·
  <a href="README-ES.md">Español</a>
</p>

<p align="center">
  <strong>Your local Telegram archive</strong><br>
  Archive messages and media and explore chats in one open-source application
</p>

<p align="center">
  <a href="https://github.com/DamianMorozov/OpenTgResearcher/releases/latest"><strong>Download</strong></a> ·
  <a href="#connecting-to-telegram-and-the-session-file">First run</a> ·
  <a href="SCREENSHOTS.md">Screenshots</a> ·
  <a href="https://t.me/OpenTgResearcher">Support</a>
</p>

<p align="center"><sub>Desktop for Windows · Console for the command line · Local SQLite database</sub></p>

---

## What OpenTgResearcher does

The application connects through your Telegram account and works with the chats, groups, and channels it can access.

- **Collect messages** in a local SQLite database. Save message text and metadata for browsing and analysis.
- **Download media** to a folder of your choice. Save photos, videos, audio, and documents, with options for filters, file naming, and thumbnails.
- **Explore chats** by ID, username, or title in the saved list. Browse chat descriptions, content, and statistics.
- **Explore participants** using the available information about users and chat members. Match participants to their saved messages.
- **Resume collection** from the saved position. Skip files already downloaded and download zero-byte files again.
- **Connect through a proxy** using HTTP, SOCKS5, or MTProto. Desktop can import proxies from Telegram Desktop and check whether their servers are reachable.

OpenTgResearcher is suitable for personal archiving, community research, and open-source intelligence (OSINT) analysis of accessible Telegram data. It comes in two versions, Desktop for Windows and Console for the command line.

<p align="center">
  <a href="SCREENSHOTS.md"><img src="Assets/v0.8.1000/OpenTgResearcherDesktop_02_Main.png" alt="OpenTgResearcher Desktop home page showing the profile, connection status, and quick access to the archive" width="900"></a>
</p>
<p align="center"><sub>Desktop 0.8.1000 · Demo data · <a href="SCREENSHOTS.md">All screenshots</a></sub></p>

## Documentation

| Section | Links |
| --- | --- |
| **Getting started** | [Guides](Docs/GUIDES-ENG.md) · [Connect to Telegram](#connecting-to-telegram-and-the-session-file) · [Screenshots](SCREENSHOTS.md) |
| **Project** | [Changelog](CHANGELOG.md) · [Download statistics](RELEASES.md) · [Task list](TODO.md) |
| **Development** | [Developer guide](README-DEV.md) · [Architecture](ARCHITECTURE.md) · [License](LICENSE.md) |

## Download

- [All releases](https://github.com/DamianMorozov/OpenTgResearcher/releases)
- [Latest release](https://github.com/DamianMorozov/OpenTgResearcher/releases/latest)

## GitHub community

- [GitHub repository](https://github.com/DamianMorozov/OpenTgResearcher)
- [Report a bug](https://github.com/DamianMorozov/OpenTgResearcher/issues)
- [Discussions](https://github.com/DamianMorozov/OpenTgResearcher/discussions)

## User support

- [OpenTgResearcher Telegram group](https://t.me/OpenTgResearcher)

## Docker

- [Docker image](https://hub.docker.com/repository/docker/damianmorozov/opentgresearcher-console)

## Installation requirements

- For builds that do not bundle the runtime, install .NET Runtime 10 and ASP.NET Core Runtime 10.
- [Register a Telegram application](https://my.telegram.org/apps).
- Save the `App api_id` and `App api_hash` values from the `App configuration` section.

## Managing proxies in Desktop

If you need a proxy to connect, open **Proxies** and follow these steps.

1. Select **Create**, enter the type, server, and port, then save. Enter a username, password, or MTProto secret if required.
2. Select **Check all proxies** to test whether the servers are reachable. Telegram connectivity may still depend on the proxy configuration.
3. Right-click the proxy entry and select **Apply proxy**. Then connect to Telegram on the **Client connection** page.

To import proxies, close Telegram Desktop, enter the path to its `tdata` folder, and select **Import from Telegram Desktop**. Choose the proxy you want to use after import.

## Connecting to Telegram and the session file

For your first sign-in, open **Client connection**. The **Sign-in wizard** guides you through the following steps.

1. Enter the API ID and API hash you obtained from [my.telegram.org](https://my.telegram.org/apps).
2. Enter your phone number with its country code and select a proxy if needed.
3. Enter the requested Telegram code and, if two-step verification is enabled, your password.

Use the **Connection center** to reconnect. Select **Sign-in wizard** to open the wizard again.

The **session file** keeps you signed in across app launches. Set its location under **Settings** → **Profile**. If the file cannot be read, check the API ID, API hash, and selected file. **Reset session…** deletes the session file after confirmation and retains your connection credentials. Sign in again after resetting the session.

A **profile** stores a name, a database location, and a session file location. Create profiles for different accounts under **Settings** → **Profile**. Select a profile there or on the splash screen. The application restarts when switching database or session files. Deleting a profile keeps its files on disk. At least one profile must remain.

## Desktop home page

The **Launch center** shows the current profile and connection status. From here you can connect to Telegram and open chats, network activity, storage, or settings. The storage card shows the database size.

**Continue working** lists recently opened chats. The first-run guide, application information, and project links are at the bottom of the page.

## Working with a chat

1. Open a chat from the **Chats** page.
2. Select a download folder and configure how to save messages and files.
3. Select **Start chat parsing**. The application saves the chat settings automatically before parsing begins.

Downloaded messages and media are available in the **Content** tab. Participant information and statistics are in the adjacent tabs. Refresh **Content** after downloading to see the latest results.

Use **Network activity** to track, pause, resume, or stop parsing. You can parse several chats at the same time. When parsing a chat again, the application reuses files already on disk and downloads empty files again.

## Desktop toolbar and updates

Use the toolbar to:

- Refresh the current page.
- Change the language or theme. The application saves your selection immediately.
- Show or hide sensitive data using the eye button.
- Open the updates section in Settings.

Settings offers **Check for updates** and **Check preview release**. The application asks before installing a preview release.

Automatic updates are available in the installed version of Desktop. After downloading an update, the application finishes current operations and restarts. You can check for updates while disconnected from Telegram.

## Closing Desktop

When you close the application, it stops parsing all chats, disconnects from Telegram, and releases the session file. Your Telegram sign-in is retained for the next launch.

## Keywords

OpenTgResearcher, Telegram archive, Telegram downloader, chat export, chat research, media downloader, SQLite, OSINT

---

## Animation

<details>
<summary>Watch the Desktop startup animation</summary>

<p align="center"><img src="Assets/Animations/OpenTgResearcherDesktop_SplashScreen.gif" alt="OpenTgResearcher Desktop splash screen animation" width="900"></p>

</details>
