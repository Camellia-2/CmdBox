# CMD Box Collect · 命令盒子集

> 一款 Windows 上的命令行速查与收藏工具：把常用命令整理成卡片，搜索即用，一键复制。
>
> A Windows command-line cheat-sheet and bookmark tool. Organize your commands, search them, copy with one click.

![主界面 Main window](screenshots/main.png)

---

## 中文

### 简介

CMD Box Collect（命令盒子集）是一个纯本地的 Windows 桌面工具，用来收录、整理、速查你日常用到的命令行。所有数据都保存在你自己电脑上，不联网、不上传、不需要账号。

### 功能特性

- **多级分类**：自定义任意层级分类，拖动分类条或列表项即可排序、跨级移动
- **命令卡片**：每条命令包含名称、用途、语法模板、常用命令（复制即用）、关键词、说明
- **中英双语**：界面与内容都支持中文 / English 随时切换
- **一键复制**：点「复制」把命令写入剪贴板，复制后自动提示
- **我的收藏**：常用命令一键收藏，系统内置「我的收藏」分类
- **语法高亮**：自动识别 Shell / PowerShell / CMD / SQL / HTML / JSON / Python / Node.js / Docker / Kubernetes / Git 等语法并着色
- **详情页就地编辑**：可直接在详情里添加、删除单条常用命令，无需打开弹窗
- **对照表（内置速查）**：Linux 目录结构 + 常用端口说明两页，带图标、支持模糊搜索
- **IP / 端口检测**：输入 `IP` 或 `IP:端口` 回车即可解析域名、Ping 延迟、TCP 端口连通性检测，并一键跳转 ping.pe 做多节点检测
- **导入导出**：JSON / CSV / TXT / Markdown 四种格式；Markdown 导出后可直接在 Obsidian、Typora、VS Code、GitHub 中阅读，也能原样导回
- **自动备份**：每次写入前自动备份，保留最近 30 份，可在软件内一键恢复
- **自适应窗口**：窗口大小随拖动自适应，并记住上次关闭时的尺寸

### 快速开始

1. 在 [Releases](../../../releases) 下载 `CMDBoxCollect.exe`
2. 双击运行（Windows 10 / 11 自带 .NET Framework 4.8，无需安装其他依赖）
3. 首次启动会自动生成分类骨架与数据文件，直接在右上角「新建命令」开始收录

### 只用到一个 exe

程序是**单文件绿色版**：

- 发行版只需要 `CMDBoxCollect.exe` 一个文件，图标、清单、关于页头像等资源都已编译进 exe
- 首次运行会在 exe 同目录生成 `CMDBoxCollect.data.json`（你的命令数据）和 `backup/`（自动备份）
- exe 所在目录不可写时（例如放在 `C:\Program Files`），数据会自动保存到 `%APPDATA%\CMDBoxCollect\`
- 不依赖项目源码目录（`src/`）、不需要安装 .NET SDK、不写注册表

> 换电脑时复制 exe（连同 `CMDBoxCollect.data.json`）即可，或者用「导入导出」把数据带走。

### 使用说明

| 操作 | 方式 |
| --- | --- |
| 搜索命令 | 顶部搜索框，支持空格分词（如「端口 监听」） |
| 选择命令 | 点击列表项，或按 `↑` `↓` |
| 复制常用命令 | 详情页「常用命令」行右侧「复制」按钮 |
| 新建命令 | 右上角「＋ 新建命令」 |
| 分类管理 | 右上角「分类管理」 |
| 导入 / 导出 / 备份 | 右上角「导入导出」 |
| 内置对照表 | 右上角「对照表」（Linux 目录 + 常用端口） |
| 中英切换 | 右上角「EN / 中」 |
| IP / 端口检测 | 顶部右侧输入框，回车执行 |
| 关于 | `F1` |

**常用命令输入格式**：编辑命令时，「常用命令」每行一条，格式为 `命令 => 说明`（`=>` 两边要有空格）。例如：

```text
systemctl restart nginx => 重启 Nginx 服务
```

### 导入导出与备份

- 导出格式：`JSON` / `CSV` / `TXT` / `Markdown`
- Markdown 导出结构：按分类分节，每条命令包含用途、语法、关键词、示例代码块与说明，可直接在支持 Markdown 的工具中阅读
- Markdown 文件末尾有一行不可见的 `<!-- CMDBoxCollect-Data: ... -->` 注释，保存完整数据；保留它才能无损导回
- 一键导出全部：可选 `JSON` 或 `Markdown` 作为整库备份
- 自动备份位于 exe 同目录 `backup/`，保留最近 30 份

JSON 备份建议使用 Chrome / Edge 直接拖入查看，或用 VS Code、Notepad++ 打开；需要阅读时可导出 Markdown 版本。

### 系统要求

- Windows 10 / 11（x64）
- .NET Framework 4.8（系统自带）

---

## English

### Overview

CMD Box Collect is a local-only Windows desktop utility for collecting, organizing and quickly looking up command-line snippets. All data stays on your own machine — no network, no upload, no account.

### Features

- **Multi-level categories** — build any hierarchy; drag category chips or list items to reorder and move across levels
- **Command cards** — name, purpose, syntax template, ready-to-copy examples, keywords and notes
- **Bilingual UI & content** — switch between 中文 and English at any time
- **One-click copy** — writes the command to your clipboard with a toast confirmation
- **Favorites** — star any command; a built-in Favorites category is always available
- **Syntax highlighting** — auto-detects Shell / PowerShell / CMD / SQL / HTML / JSON / Python / Node.js / Docker / Kubernetes / Git and more
- **Inline editing** — add or remove individual examples right inside the detail view
- **Built-in cheat sheet** — Linux directory structure and common ports, with fuzzy search
- **IP / port checker** — type `IP` or `IP:port` and press Enter to resolve DNS, ping latency and test TCP connectivity; jump to ping.pe for multi-node checks
- **Import / export** — JSON, CSV, TXT and Markdown; exported Markdown is readable in Obsidian, Typora, VS Code or GitHub, and can be imported back losslessly
- **Automatic backups** — a snapshot before every write, keep the latest 30, restorable in-app
- **Responsive window** — adapts while resizing and remembers its size on next launch

### Quick start

1. Download `CMDBoxCollect.exe` from [Releases](../../../releases)
2. Run it (Windows 10 / 11 ship with .NET Framework 4.8 — nothing else to install)
3. A category skeleton and data file are created on first launch; click "＋ New command" to start

### One exe is all you need

This is a **portable single-file app**:

- Only `CMDBoxCollect.exe` is required — icon, manifest and the about-page logo are embedded
- On first run it creates `CMDBoxCollect.data.json` (your data) and a `backup/` folder next to the exe
- If that folder is not writable (e.g. `C:\Program Files`), data goes to `%APPDATA%\CMDBoxCollect\`
- No dependency on the `src/` project folder, no .NET SDK, no registry entries

> To move to another machine, copy the exe together with `CMDBoxCollect.data.json`, or use Export.

### Usage

| Action | How |
| --- | --- |
| Search | Top search box, space-separated terms (e.g. `port listen`) |
| Select | Click an item, or use `↑` `↓` |
| Copy an example | "Copy" button on each example row |
| New command | "＋ New command" (top right) |
| Categories | "Categories" (top right) |
| Import / Export / Backup | "Import/Export" (top right) |
| Cheat sheet | "Reference" (top right) |
| Language | "EN / 中" (top right) |
| IP / port check | Input box at top right, press Enter |
| About | `F1` |

**Example format**: one example per line as `command => description` (spaces around `=>` required).

### Notes

- Export formats: JSON / CSV / TXT / Markdown
- The Markdown export keeps a hidden `<!-- CMDBoxCollect-Data: ... -->` comment at the end; keep it for lossless re-import
- Automatic backups live in `backup/` next to the exe (latest 30 kept)

### Requirements

- Windows 10 / 11 (x64)
- .NET Framework 4.8 (included with Windows)

---

![对照表 Reference](screenshots/reference.png)
![IP / 端口检测 IP & port check](screenshots/net-check.png)

Version **v1.0.0** · by Camellia
