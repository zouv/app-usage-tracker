<div align="center">

<img src="src/AppUsageTracker/Assets/app.png" width="128" height="128" alt="时迹应用图标" />

<h1>时迹 · app-usage-tracker</h1>

<p><strong>Windows 软件使用时长统计工具</strong></p>

<p>
默认只记录「已配置软件 + 前台激活 + 未锁屏 / 休眠 + 未空闲」的有效使用时长，<br />
帮你搞清楚时间都花在了哪里。
</p>

<p>
  <a href="README-EN.md">🇬🇧 English</a> ·
  <a href="#-功能特性">功能特性</a> ·
  <a href="#-界面预览">界面预览</a> ·
  <a href="#-快速开始">快速开始</a> ·
  <a href="#-技术栈">技术栈</a> ·
  <a href="#-相关文档">文档</a>
</p>

<p>
  <a href="https://github.com/zouv/app-usage-tracker/releases"><img src="https://img.shields.io/github/v/release/zouv/app-usage-tracker?style=flat-square&amp;label=release&amp;color=orange" alt="Release" /></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?style=flat-square&amp;logo=windows&amp;logoColor=white" alt="Platform" />
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&amp;logo=dotnet&amp;logoColor=white" alt=".NET 8" />
  <img src="https://img.shields.io/badge/UI-WPF-68217A?style=flat-square" alt="WPF" />
  <img src="https://img.shields.io/badge/license-%E6%9C%AA%E6%8C%87%E5%AE%9A-lightgrey?style=flat-square" alt="License" />
  <a href="https://github.com/zouv/app-usage-tracker/stargazers"><img src="https://img.shields.io/github/stars/zouv/app-usage-tracker?style=flat-square&amp;label=stars&amp;color=yellow" alt="Stars" /></a>
</p>

</div>

---

## ✨ 功能特性

- **前台有效统计**：只统计已配置并启用的软件；锁屏、休眠、空闲、手动暂停和隐私模式期间不累计时长。
- **Running 模式**：除前台窗口外，也可按进程是否运行来累计，适合需要后台计时的软件。
- **原始会话可追溯**：每次开始 / 结束 / 原因都有记录，统计数据可从会话重建，支持补录、修改、合并与删除。
- **多维度统计**：日 / 周 / 月 / 年 / 全部时间，包含软件排行、趋势柱状图和软件详情。
- **今日概览**：当前软件、连续与累计时长、可缩放活动时间线和今日排行，支持暂停 / 继续监听。
- **桌面倒计时定时器**：独立导航页设置倒计时，支持置顶可拖拽面板，结束时自动锁屏或显示全屏桌布。
- **托盘常驻**：后台运行、托盘菜单、开机自启、浅 / 深主题、全局快捷键呼出 / 隐藏、单实例运行。
- **本地优先**：数据仅存本机（JSON），支持备份、恢复、完整性检查与 CSV 导出；默认不记录窗口标题、文档名或网址。
- **中英文界面**：内置中英文文案，可随时切换。

## 🖼️ 界面预览

> 以下为早期界面设计稿，实际界面以运行效果为准。

| 概览 | 软件管理 |
| --- | --- |
| ![概览](docs/assets/software-usage-duration-design/01-overview.png) | ![软件管理](docs/assets/software-usage-duration-design/02-software-management.png) |

| 统计分析 | 设置 |
| --- | --- |
| ![统计分析](docs/assets/software-usage-duration-design/03-statistics.png) | ![设置](docs/assets/software-usage-duration-design/04-settings.png) |

## 🚀 快速开始

### 下载安装

普通用户可直接从 [Releases](https://github.com/zouv/app-usage-tracker/releases) 下载：

- `AppUsageTracker_<版本>_x64-setup.exe`：安装版，per-user 安装到 `%LOCALAPPDATA%\Programs\AppUsageTracker`，无需管理员权限，提供开始菜单 / 可选桌面快捷方式与卸载入口。
- `AppUsageTracker_<版本>_x64-unpack.zip`：免安装版，解压后双击 `AppUsageTracker.exe`。

安装版与免安装版都自包含 .NET 运行时，支持 Windows 10 / 11 x64。首次运行后可在「软件管理」中扫描或添加要统计的软件。

### 从源码构建

环境要求：

- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)（或兼容的更高版本）
- Git Bash（运行 `manager.sh` / `check-docs.sh`；也可直接使用根目录 BAT 脚本）

```bash
sh manager.sh build   # 构建解决方案
sh manager.sh start   # 启动应用
```

## 🧭 使用流程

1. 在「软件管理」中扫描运行中的软件，或手动添加可执行文件。
2. 启用软件监听，并按需要选择前台或 Running 统计模式。
3. 在「概览」查看当前软件、今日统计和活动时间线。
4. 在「统计分析」切换日 / 周 / 月 / 年 / 全部时间，查看排行与趋势。
5. 在「时间记录」按软件或来源筛选、补录或修正异常记录，并按当前条件导出 CSV。
6. 在「设置」调整空闲阈值、语言、主题、开机启动、托盘、全局快捷键、通知和隐私选项。

## 🔒 数据与隐私

所有统计数据默认仅保存在本机 `%AppData%\AppUsageTracker\`：

| 文件 | 用途 |
| --- | --- |
| `usage_config.json` | 应用设置 |
| `tracked_apps.json` | 已配置软件 |
| `activity_sessions.json` | 原始会话（事实数据源） |
| `daily_aggregates.json` | 可重建的日汇总 |
| `manual_corrections.json` | 手动修正 |
| `logs\app.log` | 运行日志 |

- 默认不持久化窗口标题、文档名或网址。
- 锁屏、休眠、暂停和隐私模式期间不累计有效时长。
- 写入采用临时文件与原子替换，并保留 `.bak` 备份；文件损坏时回退备份或默认值，不阻断启动。
- 设置页可创建 / 恢复 ZIP 备份（仅含业务 JSON）并做完整性检查。

## 🛠️ 开发命令（manager.sh）

| 命令 | 说明 |
| --- | --- |
| `build` | 构建解决方案，可追加 `dotnet build` 参数 |
| `start` | 启动 WPF 应用，可追加 `dotnet run` 参数 |
| `test` | 运行单元测试，可追加 `dotnet test` 参数 |
| `icon` | 重新生成应用图标（`Assets/app.ico` + `app.png`） |
| `package` | 打包 dev 调试 zip、release 免安装目录 / zip、per-user setup 与 SHA256SUMS 到 `dist/`，可追加发布参数 |
| `pack` | `package` 的兼容别名 |
| `release` | 按 `release <version>` 升级版本号并打包（本地，不含 git / CHANGELOG） |
| `clean` | 清理构建、发布和运行时产物 |
| `help` | 显示帮助 |

所有命令统一以 `sh manager.sh <命令>` 形式运行；文档体检使用 `sh check-docs.sh`。

Windows 用户也可不装 Git Bash，直接双击运行 `.bat` 脚本；公共逻辑位于 `scripts/*.ps1`。除 `package.bat` 固定使用 Windows PowerShell 外，其余入口自动选用 PowerShell 7 或 Windows PowerShell：

| 脚本 | 说明 |
| --- | --- |
| `build.bat` | 构建解决方案（参数 `Debug` / `Release`，可追加 `dotnet build` 参数） |
| `test.bat` | 运行全部测试项目（参数 `Debug` / `Release`，可追加 `dotnet test` 参数） |
| `dev.bat` | 开发入口：强制关闭已运行实例后重新构建 Debug 并启动，可追加应用参数 |
| `run.bat` | 启动已构建应用；缺少对应配置时先构建（参数 `Debug` / `Release`） |
| `stop.bat` | 请求正常关闭并等待；不会强制结束进程，托盘常驻时需从托盘菜单退出 |
| `status.bat` | 查看应用进程与脚本启动记录 |
| `package.bat` | 打包 dev 调试 zip、release 免安装目录 / zip、per-user setup 与 SHA256SUMS 到 `dist/`（检测到运行实例先询问） |
| `publish.bat` | 兼容旧入口，等价于 `package.bat`；旧的 `self` / `fx` 参数忽略 |
| `clean.bat` | 清理受管的构建产物；应用运行时拒绝执行，不删除用户数据 |
| `ci.bat` | 一键流水线：clean → build Release → test Release → package |

BAT 脚本默认在结束后暂停；`package.bat` 为便于 CI / 自动化不暂停。自动化调用其它脚本可设置 `APP_USAGE_TRACKER_NO_PAUSE=1` 跳过暂停。

## 📦 打包与发布

```bash
sh manager.sh package
```

版本号单一来源是 `src/AppUsageTracker/AppUsageTracker.csproj` 的 `<Version>`。产物：

| 路径 | 内容 |
| --- | --- |
| `dist/dev/AppUsageTracker_<版本>_x64-unpack-debug.zip` | Debug 构建 + 构建日志 + `build-info.txt`，zip 内有同名顶层目录 |
| `dist/release/unpack/` | Release win-x64 自包含单文件免安装目录（含 README 与离线截图资源） |
| `dist/release/AppUsageTracker_<版本>_x64-unpack.zip` | 从 `unpack` 内部打包，解压后 exe 直接在 zip 根下 |
| `dist/release/AppUsageTracker_<版本>_x64-setup.exe` | Inno Setup 6 per-user 安装包，从 `unpack` 生成 |
| `dist/release/SHA256SUMS.txt` | 上传资产（正式 zip + setup）的 SHA256 |

打包会先在唯一暂存目录校验程序集版本与 zip 内容，成功后事务更新 `dist/dev` / `dist/release`，失败回滚并保留暂存现场。若检测到运行中的 AppUsageTracker，会列出进程并询问，只有输入 `Y` 才关闭并继续，其它输入取消。

## 🧱 技术栈

| 领域 | 选型 |
| --- | --- |
| 语言 / 运行时 | C# / .NET 8（`net8.0-windows`） |
| 桌面 UI | WPF |
| 架构模式 | MVVM（CommunityToolkit.Mvvm 8.3.2） |
| 前台监听 | Win32 P/Invoke（WinEventHook / 前台窗口） |
| 持久化 | System.Text.Json（本地 JSON，原子写入） |
| 系统托盘 | WinForms NotifyIcon |
| 测试 | xUnit |

## 📁 项目结构

```text
app-usage-tracker/
├── src/AppUsageTracker/          WPF 主项目（Models/Services/ViewModels/Views/Themes/Controls）
├── tests/AppUsageTracker.Tests/  xUnit 单元测试
├── docs/                         使用、技术、设计与界面资源
├── tools/                        图标生成与 UI 截图脚本
├── scripts/                      BAT 对应的 PowerShell 构建、运行与发布逻辑
├── .claude/                      共享文档检查 hook 与按需技能
├── manager.sh                    构建、运行、测试与发布统一入口
├── check-docs.sh                 文档体系机械检查
├── AGENTS.md                     AI 长期工作规则
├── ARCHITECTURE.md               代码链路图谱
├── ROADMAP.md                    总体计划与里程碑
├── CHANGELOG.md                  面向使用者的版本记录
└── HANDOFF.md                    进行中的跨会话状态
```

## 🤝 贡献

欢迎通过 [Issues](https://github.com/zouv/app-usage-tracker/issues) 反馈问题或提出建议，也欢迎提交 Pull Request：

1. 提交前运行 `sh manager.sh build`、`sh manager.sh test` 与 `sh check-docs.sh`。
2. 保持改动聚焦，并遵循现有代码风格与 MVVM 分层。
3. 结构、接口或长期约束变化时同步更新 `ARCHITECTURE.md`；使用者可感知的改动记入 `CHANGELOG.md` 的 `[未发布]`。

## 📚 相关文档

> 文档目前以中文为主。

- [文档目录](docs/00-目录.md)
- [使用说明](docs/02-使用说明.md)
- [技术栈说明](docs/01-技术栈说明.md)
- [产品设计文档](docs/design/software-usage-duration-design.md)
- [架构图谱](ARCHITECTURE.md)
- [开发路线图](ROADMAP.md)
- [版本变更记录](CHANGELOG.md)

## ⚖️ 许可证

本项目暂未指定开源许可证（License）。在补充许可证前，使用与分发前请先与作者确认。
