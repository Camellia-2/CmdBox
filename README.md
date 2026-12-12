<p align="center">
  <img src="banner.png" alt="CMDBox & CMDBox Collect" width="820">
</p>

<h1 align="center">CMDBox · 命令盒子</h1>

<p align="center">
  <b><a href="#中文">中文</a></b> &nbsp;·&nbsp; <b><a href="#english">English</a></b>
</p>

<p align="center">
  两个可以随时使用的 命令速查和备忘 小工具，适合网络运维和各种命令的学习使用者，单文件绿色版，不安装、不联网、不写注册表。<br>
  Two handy tools—Command Quick Reference and Notes—that can be used at any time. They are suitable for network operations and maintenance professionals and for anyone learning various commands. Each is a single-file, standalone version: no installation required, no internet connection needed, and no registry modifications required.
</p>

---

<a id="中文"></a>

# 中文

## 两个工具的主要区别和怎么选择

**`CMD Box`** 是作者初期为了自用而编写，目前内置 745 条常用命令，恰巧这些命令也符合你的使用习惯，那么你装上就能查用；**`CMDBox Collect`** 是在发布前重新编译从 **`CMDBox`** 衍生而来，它是空白开始，你可以自由编辑分类，按自己的系统和软件习惯往里收命令，并在**CMD Box**的基础上做了小幅度优化和升级；两个可以同时使用，互不干扰。

## 一览：**`CMD Box & CMD Box_Collect`**

| | CMD Box | CMD Box_Collect |
| --- | --- | --- |
| 一句话 | 省事，打开就有 745 条 | 自由，只收你自己用的 |
| 命令从哪来 | 内置，作者整理好 | 你自己建，从空白开始 |
| 能否编辑 | 不能，只读速查 | 能，增删改、拖动分类、就地编辑 |
| 收藏 | 无 | 有，内置「我的收藏」 |
| 界面语言 | 中文 | 中文 / English 随时切 |
| 语法高亮 | 无 | Shell / PowerShell / CMD / SQL / JSON / Python / Docker / K8s / Git 等 |
| 导入导出 | 无 | JSON / CSV / TXT / Markdown，可无损导回 |
| 自动备份 | 无 | 每次写入前快照，保留最近 30 份 |
| 附加工具 | 无 | 内置对照表、IP / 端口连通性检测 |
| 数据存放 | 全部编译在 exe 内 | exe 同目录 `CMDBoxCollect.data.json` + `backup/` |
| 系统要求 | Win 7 SP1 ~ Win 11 | Win 7 SP1 ~ Win 11 |
| 体积 | 约 583 KB | 约 210 KB |
| 下载 | `CMDBox.exe` | `CMDBoxCollect.exe` |

不想折腾、立刻要查命令 → 用 **`CMD Box`**；有自己的命令习惯、想攒一套私人库 → 用 **`CMD Box_Collect`** 都在 [Releases](../../releases/latest) 里下载。

**继续看** [CMD Box说明](#cmd-box--说明) 或 [CMD Box_Collect说明](#cmd-box_collect--说明)

---

## CMD Box —— 说明

### 它是什么

Windows 桌面上的命令速查本。运维、学习备忘、开发常遇到「知道要干什么，想不起命令怎么写」：翻太慢，搜网页又常是过时片段。CMD Box 把 **745 条命令与工具、6003 条可直接执行的用法**按「系统 → 用途 → 命令」三层归好，每条给一句大白话用途、参数语法、6～20 条真实可跑的写法，点一下就复制。

### 功能

- **三层分类**：一级选系统（全部 / Debian / Ubuntu / Kali / Docker / Windows），二级选用途，三级再细分（Kali 分「系统命令 / 软件工具」，Windows 分「CMD / PowerShell / 系统工具」）
- **模糊搜索**：中文说人话就行。搜「看端口被谁占用」能出 lsof、ss、netstat；搜「怎么查坏道」出 smartctl、badblocks
- **全键盘操作**：`←→` 选分类并自动展开下一级，`↑↓` 换层级，`Enter` 复制，`PageUp / PageDown / Home / End` 翻列表，`F1` 关于
- **一键复制**：每条用法右侧有独立「复制」按钮，只复制命令本身，不带说明文字
- **单文件**：命令库、图标、头像全部编进 exe，没有额外数据文件要跟着走

### 怎么用

| 我想 | 怎么做 |
| --- | --- |
| 找一条命令 | 顶部搜索框直接说人话，或点分类逐层选 |
| 切系统分类 | 点顶部标签，或按 `←` `→` |
| 换层级 | `↑` `↓` |
| 复制某条用法 | `Enter`，或点那行右侧「复制」 |
| 快速翻列表 | `PageUp` / `PageDown`，跳头尾用 `Home` / `End` |
| 清空搜索 | `Esc` |
| 看作者与版本 | `F1` |

### 覆盖范围

| 分类 | 内容 | 条数 |
| --- | --- | --- |
| 全部 | 不筛选 | 745 |
| Debian | 含通用命令 | 274 |
| Ubuntu | 含通用命令 | 259 |
| Kali | 系统命令 + 202 个渗透测试工具 | 450 |
| Docker | Docker 命令 + Compose | 40 |
| Windows | CMD + PowerShell + 系统工具 | 172 |

专项条目也做了：网络排错一条龙（查 → 连 → 断 → 忘 → 修 → 测）、存储与磁盘（smartctl / badblocks / LVM / mdadm / nvme / fstrim / hdparm）、权限被拒排查、服务起不来排查、MAC 地址操作、wpa_cli 等。

### 下载与运行

到 [Releases](../../releases/latest) 下载 `CMD Box.exe`，双击即用。

**运行环境**：Windows 7 SP1 ~ Win 11 ；Win7 需要安装 .NET Framework 4.8（Win10 1903 之后、Win11 已自带）。

---

## CMD Box_Collect —— 说明

### 它是什么

纯本地自建、自由分类、可编辑的命令收藏夹；单文件运行，体积小，方便携带；按自己的系统和软件习惯，一层层建分类、一条条收命令，攒成只属于你的命令库。数据全在本机，不联网、不上传、不要账号。

### 功能

- **多级自定义分类**：想建几层建几层，拖动分类条或列表项即可排序、跨级移动
- **命令卡片**：每条包含名称、用途、语法模板、常用命令（复制即用）、关键词、说明
- **中英双语**：界面与内容随时切换
- **我的收藏**：一键收藏常用命令，系统内置「我的收藏」分类
- **语法高亮**：自动识别 Shell / PowerShell / CMD / SQL / HTML / JSON / Python / Node.js / Docker / Kubernetes / Git 等着色
- **详情页就地编辑**：直接在详情里加删单条常用命令，不用开弹窗
- **内置对照表**：Linux 目录结构 + 常用端口两页速查，带图标、支持模糊搜索
- **IP / 端口检测**：输入 `IP` 或 `IP:端口` 回车，解析域名、Ping 延迟、TCP 端口连通性，还能一键跳 ping.pe 做多节点检测
- **导入导出**：JSON / CSV / TXT / Markdown 四种；导出的 Markdown 能直接在 Obsidian、Typora、VS Code、GitHub 里读，也能原样导回
- **自动备份**：每次写入前快照，保留最近 30 份，软件内一键恢复
- **窗口自适应**：拖动缩放自动重排，并记住上次关闭时的尺寸

### 怎么用

| 我想 | 怎么做 |
| --- | --- |
| 搜命令 | 顶部搜索框，支持空格分词（如「端口 监听」） |
| 选命令 | 点列表项，或按 `↑` `↓` |
| 复制常用命令 | 详情页「常用命令」行右侧的「复制」 |
| 新建命令 | 右上角「＋ 新建命令」 |
| 管理分类 | 右上角「分类管理」 |
| 导入 / 导出 / 备份 | 右上角「导入导出」 |
| 查目录或端口 | 右上角「对照表」 |
| 中英切换 | 右上角「EN / 中」 |
| 测 IP / 端口 | 顶部右侧输入框，回车 |
| 看作者与版本 | `F1` |

**常用命令的写法**：编辑命令时，「常用命令」每行一条，格式 `命令 => 说明`（`=>` 两边要有空格），例如：

```text
systemctl restart nginx => 重启 Nginx 服务
```

### 数据、备份与迁移

- 首次运行在 exe 同目录生成 `CMDBoxCollect.data.json`（你的数据）和 `backup/`（自动备份）
- 放在 `C:\Program Files` 这类不可写目录时，数据自动落到 `%APPDATA%\CMDBoxCollect\`
- 换电脑：复制 exe 连同 `CMDBoxCollect.data.json`，或用「导入导出」把数据带走
- Markdown 导出文件末尾有一行不可见的 `<!-- CMDBoxCollect-Data: ... -->` 注释，保留它才能无损导回

### 下载与运行

到 [Releases](../../releases/latest) 下 `CMDBoxCollect.exe`，双击即用。

**运行环境**：Windows 7 SP1 ~ Win 11 ；Win7 需要安装 .NET Framework 4.8（Win10 1903 之后、Win11 已自带）。

---

## 常见问题

**如`CMD Box`遭遇报毒**
纯属误报，仅`CMD Box`有小概率可能误报的情况，因为`CMD Box`记录了很多Kali的使用命令,又是单文件小体积
无签名的可执行文件，很容易被误报，详情具体可参考[关于可能会小概率报毒的说明](./ANTIVIRUS-NOTICE.md)



**需要联网吗？**

两个版本都不联网，所以也没有"检查更新"这类功能。

**Windows 7 能用吗？**

可以，Windows 7 SP1 / 8.1 / 10 / 11，32 位与 64 位均可；
需要 **`.NET Framework 4.8`**（Win10 1903 之后、Win11 已自带，Win7 需先装

**能放 U 盘里带走吗？**

可以，两个都是单文件绿色版。Collect 记得把 `CMDBoxCollect.data.json` 一起拷走。

**Linux / macOS 能用吗？**

图形界面基于 WinForms，只能在 Windows 上运行,如有macOS等需求可以反馈。

---

## 从源码编译（CMD Box）

不需要 Visual Studio，也不需要 .NET SDK，系统自带的 C# 编译器就够：

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 ^
  /out:CMDBox.exe /win32icon:src\app.ico /win32manifest:src\app.manifest ^
  /resource:src\data.txt,data.txt /resource:src\about_logo.png,about_logo.png ^
  /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll ^
  src\AssemblyInfo.cs src\Program.cs src\AboutForm.cs src\MainForm.cs
```

编译前先退出正在运行的 `CMDBox.exe`，否则会报文件占用。

## 仓库结构

```
src/                  CMDBox 源码
  Program.cs          数据加载、搜索排序、自绘控件（列表、标签栏、详情页）
  MainForm.cs         主窗口布局、分类联动、快捷键、自检
  AboutForm.cs        关于窗口
  AssemblyInfo.cs     版本与作者信息
  app.manifest        DPI 与系统兼容声明
  app.ico             程序图标
  about_logo.png      关于页头像（内嵌）
  data.txt            命令库，Tab 分隔 8 列
screenshots/          CMDBox 界面截图
collect/              CMDBox Collect（源码、截图、独立说明）
```

`src/data.txt` 每行一条命令，8 列：

```
系统 <TAB> 分类 <TAB> 名称 <TAB> 简介 <TAB> 语法 <TAB> 示例 <TAB> 关键词 <TAB> 说明
```

示例列每条写成 `命令 || 一句话说明`，多条用 ` ;;; ` 分隔。想加自己的命令，按格式加一行重新编译即可。

---

## 关于误报

### 为什么会被报

不是因为它是病毒，而是因为它具备杀毒引擎定义的「工具类特征」：

- 命令库里确实包含安全测试方向的命令示例（如端口扫描、抓包、口令测试），这些是**文档文本**，程序不会执行它们
- 单个 exe、无代码签名、体积小、双击即运行
- 这类命中属于引擎策略，改几个字规避不了

### 三条真正有效的办法

1. **代码签名**：签名后 Windows 会显示发布者名称，SmartScreen 不再拦截，多数引擎的启发式评分会降一档。开源项目可申请 [SignPath Foundation](https://signpath.org/) 的免费签名，不必买证书。
2. **向厂商提交误报**：一旦某个引擎把文件加入白名单，全球用户都不再报。微软入口 <https://www.microsoft.com/en-us/wdsi/filesubmission>（选 "Software developer" → 上传 exe → 勾选"我认为这是误报"），360、火绒、腾讯电脑管家也都有对应入口。
   提交时用这段说明，通过率更高：
   > This is a read-only offline command reference tool. It contains a plain-text database of Linux and Windows command usages for learning and daily administration. The executable performs no network access, installs nothing, and does not execute any of the documented commands. Strings such as "msfvenom" or "reverse_tcp" are documentation text, not functional code. Please whitelist.
3. **发布时给出 SHA256**：Release 页面已附校验值，可自行比对，确认文件没有被第三方篡改。

### 建议的自保做法

- 只从本仓库的 Releases 下载，别用来路不明的转载版本
- 首次运行前用 `certutil -hashfile CMDBox.exe SHA256` 核对一下
- 如果公司电脑装了管控软件，加入信任目录即可

---

## 版权

© 2026 Camellia，基于 MIT 协议开源，详见 [LICENSE](LICENSE)。

仓库：<https://github.com/Camellia-2/CmdBox>

<p align="right"><a href="#english">English ↓</a> · <a href="#中文">回到顶部 ↑</a></p>

---
---

<a id="english"></a>

# English

Two portable, single-file Windows apps for looking up and copying command-line snippets. Neither needs installation, network access or registry writes — copy the `.exe` anywhere, even a USB stick, and run it.

## Which one?

| | CMDBox | CMDBox Collect |
| --- | --- | --- |
| Idea | Ready-made: 745 entries out of the box | Build your own library |
| Commands | Bundled, curated by the author | You create them, starting from empty |
| Editing | Read-only lookup | Full add / edit / delete, drag to reorder, inline editing |
| Favorites | — | Yes, built-in Favorites category |
| UI language | Chinese | Chinese / English, switch anytime |
| Syntax highlighting | — | Shell / PowerShell / CMD / SQL / JSON / Python / Docker / Kubernetes / Git … |
| Import / export | — | JSON / CSV / TXT / Markdown, lossless round-trip |
| Auto backup | — | Snapshot before every write, last 30 kept |
| Extras | — | Built-in cheat sheet, IP / port checker |
| Data | Compiled into the exe | `CMDBoxCollect.data.json` + `backup/` next to the exe |
| Requirements | Windows 7 SP1 / 8.1 / 10 / 11, 32 or 64-bit | Windows 10 / 11 (x64) |
| Size | ≈ 583 KB | ≈ 210 KB |
| Download | `CMDBox.exe` | `CMDBoxCollect.exe` |

Both are in [Releases](../../releases/latest).

## CMDBox

**745 entries, 6,003 copy-ready usages** for Debian, Ubuntu, Kali, Docker, CMD and PowerShell, organised as **OS → purpose → command**. Every entry has a plain-language purpose, its syntax, and 6–20 real command lines you can paste straight into a terminal.

- **Three-level categories** — pick the OS (All / Debian / Ubuntu / Kali / Docker / Windows), then a purpose, then the exact topic. Kali splits into system commands and 202 security tools; Windows splits into CMD / PowerShell / system utilities.
- **Fuzzy search** — describe the goal in Chinese ("who is using this port", "check bad sectors") and it finds the right tool (lsof, ss, netstat, smartctl, badblocks …).
- **Keyboard-first** — `←→` switch categories and auto-expand the next level, `↑↓` move between levels, `Enter` copy, `PageUp/PageDown/Home/End` scroll, `F1` about.
- **One-click copy** — a dedicated copy button on every example row copies just the command, not the description.
- **Single file** — the library, icon and avatar are all compiled into the exe.

| Category | Contents | Entries |
| --- | --- | --- |
| All | No filter | 745 |
| Debian | Includes general commands | 274 |
| Ubuntu | Includes general commands | 259 |
| Kali | System commands + 202 security tools | 450 |
| Docker | Docker + Compose | 40 |
| Windows | CMD + PowerShell + system utilities | 172 |

Requires .NET Framework 4.8 (built into Windows 10 1903+ and 11; install it first on Windows 7).

## CMDBox Collect

Your own command library, entirely local — no network, no upload, no account. Start empty and collect the commands you actually use.

- **Unlimited nested categories** — drag chips or rows to reorder and move across levels
- **Command cards** — name, purpose, syntax template, ready-to-copy examples, keywords, notes
- **Bilingual UI and content** — switch between 中文 and English at any time
- **Favorites** — star any command; a built-in Favorites category always exists
- **Syntax highlighting** — Shell, PowerShell, CMD, SQL, HTML, JSON, Python, Node.js, Docker, Kubernetes, Git and more
- **Inline editing** — add or remove individual examples right in the detail view
- **Built-in cheat sheet** — Linux directory structure and common ports, with fuzzy search
- **IP / port checker** — type `IP` or `IP:port` and press Enter to resolve DNS, measure ping and test TCP connectivity; jump to ping.pe for multi-node checks
- **Import / export** — JSON, CSV, TXT and Markdown; exported Markdown is readable in Obsidian, Typora, VS Code or GitHub and imports back losslessly
- **Automatic backups** — a snapshot before every write, latest 30 kept, restorable in-app
- **Responsive window** — adapts while resizing and remembers its size

Examples are entered one per line as `command => description` (spaces around `=>` are required):

```text
systemctl restart nginx => restart the Nginx service
```

On first run it creates `CMDBoxCollect.data.json` and `backup/` next to the exe. If that folder is not writable (e.g. `C:\Program Files`), data goes to `%APPDATA%\CMDBoxCollect\`. To move to another machine, copy the exe together with the `.json`, or use Export.

Requires Windows 10 / 11 (x64) and .NET Framework 4.8 (included).

## FAQ

**My antivirus flags the exe — is it infected?**

No. This is a self-compiled C# binary without a code-signing certificate, which heuristic engines often score as a "hack tool" because the bundled library contains security-related command examples (as plain text — the program never executes them). The app performs no network access, installs nothing and writes no registry entries. All source code is in this repository, so you can rebuild it yourself with the C# compiler that ships with Windows and compare.

If you want to help, submit it to Microsoft as a false positive: <https://www.microsoft.com/en-us/wdsi/filesubmission> → "Software developer" → upload the exe → "I believe this is a false positive". SignPath Foundation offers free code signing for open-source projects, which resolves SmartScreen warnings permanently.

Always download from this repository's Releases and verify the published SHA256.

**Does it need internet access?**

No. Neither version connects to the network, so there is no update checker either.

**Does it run on Linux or macOS?**

No — the GUI is built on WinForms, Windows only.

## Building from source (CMDBox)

No Visual Studio or .NET SDK needed; the compiler that ships with Windows is enough:

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 ^
  /out:CMDBox.exe /win32icon:src\app.ico /win32manifest:src\app.manifest ^
  /resource:src\data.txt,data.txt /resource:src\about_logo.png,about_logo.png ^
  /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll ^
  src\AssemblyInfo.cs src\Program.cs src\AboutForm.cs src\MainForm.cs
```

Close any running `CMDBox.exe` first, otherwise the linker reports a file-in-use error.

## Repository layout

```
src/                  CMDBox source
  Program.cs          data loading, search ranking, custom-drawn controls
  MainForm.cs         main window layout, category logic, shortcuts, self-test
  AboutForm.cs        about window
  AssemblyInfo.cs     version and author info
  app.manifest        DPI and OS compatibility declarations
  app.ico             application icon
  about_logo.png      about-page avatar (embedded)
  data.txt            command library, 8 tab-separated columns
screenshots/          CMDBox screenshots
collect/              CMDBox Collect (source, screenshots, its own notes)
```

Each line of `src/data.txt` is one command:

```
os <TAB> category <TAB> name <TAB> purpose <TAB> syntax <TAB> examples <TAB> keywords <TAB> notes
```

Inside the examples column each example is written as `command || short description`, separated by ` ;;; `. Add your own line and rebuild.

## License

© 2026 Camellia, released under the MIT License — see [LICENSE](LICENSE).

Repository: <https://github.com/Camellia-2/CmdBox>

<p align="right"><a href="#中文">中文 ↑</a></p>
