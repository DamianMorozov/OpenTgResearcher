<h1 align="center">OpenTgResearcher</h1>

<p align="center">
  <a href="README.md">Русский</a> ·
  <a href="README-ENG.md">English</a> ·
  <a href="README-ZH-HANS.md">简体中文</a> ·
  <a href="README-ZH-HANT.md">繁體中文</a> ·
  <a href="README-ES.md">Español</a>
</p>

<p align="center">
  <strong>您的本地 Telegram 档案</strong><br>
  在一个开源应用程序中存档消息和媒体并探索聊天
</p>

<p align="center">
  <a href="https://github.com/DamianMorozov/OpenTgResearcher/releases/latest"><strong>下载</strong></a> ·
  <a href="#telegram-connection">首次启动</a> ·
  <a href="SCREENSHOTS.md">截图</a> ·
  <a href="https://t.me/OpenTgResearcher">支持</a>
</p>

<p align="center"><sub>Desktop 用于 Windows · Console 用于命令行 · 本地 SQLite 数据库</sub></p>

---

## OpenTgResearcher 的作用

该应用程序通过您的 Telegram 帐户进行连接，并与其可以访问的聊天、群组和频道一起使用。

- **在本地 SQLite 数据库中收集消息**。保存消息文本和元数据以供浏览和分析。
- **将媒体**下载到您选择的文件夹中。保存照片、视频、音频和文档，并提供过滤器、文件命名和缩略图选项。
- **通过已保存列表中的 ID、用户名或标题探索聊天**。浏览聊天描述、内容和统计数据。
- **使用有关用户和聊天成员的可用信息探索参与者**。将参与者与他们保存的消息进行匹配。
- **从保存的位置继续收集**。跳过已下载的文件并再次下载零字节文件。
- **使用 HTTP、SOCKS5 或 MTProto 通过代理** 连接。 Desktop可以从Telegram Desktop导入代理并检查其服务器是否可达。

OpenTgResearcher 适用于可访问的 Telegram 数据的个人存档、社区研究和开源情报 (OSINT) 分析。它有两个版本，用于 Windows 的 Desktop 和用于命令行的 Console。

<p align="center">
  <a href="SCREENSHOTS.md"><img src="Assets/v0.8.1000/OpenTgResearcherDesktop_02_Main.png" alt="OpenTgResearcher Desktop 主页：配置文件、连接状态和档案快捷入口" width="900"></a>
</p>
<p align="center"><sub>Desktop 0.8.1000 · 演示数据 · <a href="SCREENSHOTS.md">所有截图</a></sub></p>

## 文档

| 章节 | 链接 |
| --- | --- |
| **入门** | [英文指南](Docs/GUIDES-ENG.md) · [连接到Telegram](#telegram-connection) · [屏幕截图](SCREENSHOTS.md) |
| **项目** | [更新日志](CHANGELOG.md) · [下载统计](RELEASES.md) · [任务列表](TODO.md) |
| **开发** | [开发者指南](README-DEV.md) · [架构](ARCHITECTURE.md) · [许可证](LICENSE.md) |

## 下载

- [所有版本](https://github.com/DamianMorozov/OpenTgResearcher/releases)
- [最新版本](https://github.com/DamianMorozov/OpenTgResearcher/releases/latest)

## GitHub社区

- [GitHub 存储库](https://github.com/DamianMorozov/OpenTgResearcher)
- [报告错误](https://github.com/DamianMorozov/OpenTgResearcher/issues)
- [讨论](https://github.com/DamianMorozov/OpenTgResearcher/discussions)

## 用户支持

- [OpenTgResearcher Telegram 组](https://t.me/OpenTgResearcher)

## Docker

- [Docker 镜像](https://hub.docker.com/repository/docker/damianmorozov/opentgresearcher-console)

## 安装要求

- 对于不捆绑运行时的构建，请安装 .NET Runtime 10 和 ASP.NET Core Runtime 10。
- [注册 Telegram 应用程序](https://my.telegram.org/apps)。
- 保存 `App configuration` 部分中的 `App api_id` 和 `App api_hash` 值。

## 管理 Desktop 中的代理

如果您需要代理进行连接，请打开 **代理** 并按照以下步骤操作。

1. 选择**创建**，输入类型、服务器和端口，然后保存。如果需要，输入用户名、密码或 MTProto 密钥。
2. 选择**检查所有代理**，测试服务器是否可达。 Telegram 连接可能仍取决于代理配置。
3. 右键单击代理条目并选择“**应用代理**”。然后在**客户端连接**页面连接Telegram。

要导入代理，请关闭 Telegram Desktop，输入其 `tdata` 文件夹的路径，然后选择 **从 Telegram 桌面版导入**。选择导入后要使用的代理。

<a name="telegram-connection"></a>

## 连接到 Telegram 和会话文件

首次登录时，打开 **客户端连接**。 **登录向导**将指导您完成以下步骤。

1. 输入您从 [my.telegram.org](https://my.telegram.org/apps) 获得的 API ID 和 API 哈希值。
2. 输入您的电话号码及其国家/地区代码，然后根据需要选择代理。
3. 输入请求的 Telegram 验证码，如果启用了两步验证，则输入您的密码。

使用**连接中心**重新连接。选择**登录向导**再次打开向导。

**会话文件** 让您在应用程序启动时保持登录状态。将其位置设置在 **设置** → **配置文件** 下。如果无法读取文件，请检查 API ID、API 哈希值和所选文件。 **重置会话…**确认后删除会话文件并保留您的连接凭据。重置会话后重新登录。

**配置文件** 存储名称、数据库位置和会话文件位置。在 **设置** → **配置文件** 下为不同帐户创建配置文件。在此处或启动屏幕上选择一个配置文件。切换数据库或会话文件时应用程序将重新启动。删除配置文件会将其文件保留在磁盘上。必须至少保留一份配置文件。

## Desktop主页

**启动中心**显示当前配置文件和连接状态。从这里您可以连接到 Telegram 并打开聊天、网络活动、存储或设置。存储卡显示数据库大小。

**继续工作** 列出最近打开的聊天。首次运行指南、应用信息和项目链接位于页面底部。

## 使用聊天功能

1. 从 **聊天记录** 页面打开聊天。
2. 选择下载文件夹并配置如何保存消息和文件。
3. 选择**开始聊天解析**。应用程序在解析开始之前自动保存聊天设置。

下载的消息和媒体可在 **内容** 选项卡中找到。参与者信息和统计数据位于相邻的选项卡中。下载后刷新**内容**即可看到最新结果。

使用 **网络活动** 来跟踪、暂停、恢复或停止解析。您可以同时解析多个聊天记录。再次解析聊天时，应用程序会重用磁盘上已有的文件并再次下载空文件。

## Desktop 工具栏和更新

使用工具栏可以：

- 刷新当前页面。
- 更改语言或主题。应用程序会立即保存您的选择。
- 使用眼睛按钮显示或隐藏敏感数据。
- 打开“设置”中的更新部分。

设置提供了 **检查更新** 和 **检查预览版本**。该应用程序在安装预览版之前会询问。

已安装的 Desktop 版本中提供自动更新。下载更新后，应用程序完成当前操作并重新启动。您可以在与 Telegram 断开连接时检查更新。

## 关闭 Desktop

当您关闭应用程序时，它会停止解析所有聊天，断开与 Telegram 的连接，并释放会话文件。您的 Telegram 登录信息将保留到下次启动时。

## 关键词

OpenTgResearcher、Telegram 存档、Telegram 下载器、聊天导出、聊天研究、媒体下载器、SQLite、OSINT

---

## 动画

<details>
<summary>观看Desktop启动动画</summary>

<p align="center"><img src="Assets/Animations/OpenTgResearcherDesktop_SplashScreen.gif" alt="OpenTgResearcher Desktop 启动动画" width="900"></p>

</details>
