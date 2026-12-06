# EBSW · End Brick Server Wizard

> 选一个文件夹，其余的交给它。
>
> A tiny Windows wizard for Minecraft servers: pick a folder, and it installs Forge / NeoForge / Fabric / Quilt, writes `eula.txt` and a start script, searches mods, and hosts a co-op room in one click.

[English](#english) · [下载](#下载) · [从源码构建](#从源码构建) · [常见问题](#常见问题)

---

## 这是什么

EBSW 是一个 Windows 上的 Minecraft **开服工具**，不是启动器，也不接管你的游戏目录。它只把「开服路上最烦的那几步」压成几个按钮：

- 选个空文件夹 → 自动下载并安装 Forge / NeoForge / Fabric / Quilt 服务端
- 自动写 `eula.txt`（`eula=true`）、生成 `开始.bat`（带好 `-Xmx` 内存参数）
- 内置模组搜索（CurseForge 国内镜像，按版本 + 加载器过滤，只列有服务端文件的），另有中文推荐清单，每页 5 个、最多 10 页
- 一键开服并联机：起服 → 等服务端就绪 → 自动建房间 → 邀请码进剪贴板
- 工具箱九个顺手小工具：Java 管理（检测 8 / 17 / 21 / 25，缺哪个自动下载到应用目录）、崩溃分析、启动自检、清理垃圾、内存优化、创建快捷方式、启动计数、模组检查、自定义文件下载

单个 exe，绿色免安装，免费。与 Mojang 无任何关联。

## 截图

| 首页 | 推荐模组 |
| --- | --- |
| ![首页](screenshots/home.png) | ![推荐模组](screenshots/mods.png) |

## 下载

- 官网：<https://ebsw.pages.dev>
- Releases：在右侧 **Releases** 里下载最新的 `EBSW.exe`

系统要求：Windows 10 / 11 x64，.NET Framework 4.x（Win10 自带）。

## 从源码构建

源码是**纯 WinForms + GDI+ 自绘**，两个 `.cs` 文件，没有任何 NuGet 依赖，用系统自带的 C# 编译器就能编。在仓库根目录双击 `build.bat`（或命令行执行 `build.bat`），产物为仓库根目录下的 `EBSW.exe`。

前提只有 `.NET Framework 4.x`（Win10 / 11 自带，`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`）。`build.bat` 会自己去 GAC 里找需要的 `UIAutomationClient.dll` / `UIAutomationTypes.dll`，不需要装 SDK。

手动编译的命令行等价于：

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe ^
  /optimize+ /codepage:65001 /win32icon:src\icon.ico /out:EBSW.exe ^
  /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /r:System.Web.Extensions.dll ^
  /r:"%WINDIR%\Microsoft.NET\assembly\GAC_MSIL\UIAutomationClient\v4.0_4.0.0.0__31bf3856ad364e35\UIAutomationClient.dll" ^
  /r:"%WINDIR%\Microsoft.NET\assembly\GAC_MSIL\UIAutomationTypes\v4.0_4.0.0.0__31bf3856ad364e35\UIAutomationTypes.dll" ^
  src\EBSW.cs src\UiKit.cs
```

## 目录结构

```
src/EBSW.cs      主程序：页面、安装流程、模组搜索、联机、工具箱
src/UiKit.cs     自绘控件库：暗色主题、Card / SoftBtn / LogView / ChipLabel
src/icon.ico     多尺寸图标（16~128 为 32 位 DIB，256 为 PNG）
build.bat        一键编译
screenshots/     README 用图
```

## 常见问题

**需要先装 Java 吗？**
不用。工具箱里的 Java 管理会检测 Java 8 / 17 / 21 / 25，缺哪个就下载到应用自己的目录，不污染系统。

**服务端日志报 `UnsupportedClassVersionError`？**
Java 版本和游戏版本对不上：1.12.2 及更早要 Java 8，1.18~1.20.4 要 17，1.20.5 之后要 21。

**朋友连不上？**
本机 `localhost` 能进、别人进不来，是网络问题不是服务端问题。用「一键开服并联机」走邀请码，别去折腾路由器。

**数据存在哪？**
应用存储目录（默认 `D:\启动器数据`，指针在 `%APPDATA%\MC服务器安装向导\store.txt`），主题、日志、下载的 Java 都在里面，删掉即恢复默认。

**会收集数据吗？**
不会。除了你主动触发的下载请求，程序不联网上报任何东西。

## English

EBSW is a tiny, free Windows wizard for Minecraft servers. Pick an empty folder; it installs a Forge / NeoForge / Fabric / Quilt server, writes `eula.txt` and a start script, offers a mod browser with filters, and can host a co-op room with a one-click invite code. Single portable exe, no installer, no telemetry. Not affiliated with Mojang.

## 许可证

MIT，见 [LICENSE](LICENSE)。本项目不包含任何 Minecraft 官方资源或模组文件。