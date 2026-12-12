# CMDBox · 命令盒子（内置命令库版）
> Fast, portable single-file command lookup for Windows & Linux — 745 entries, 6000+ copy-ready examples, offline.
> Windows 与 Linux 常用命令速查工具：单文件绿色版，免安装、不联网。

**把常用命令收进一个窗口：选系统、选用途，右边就是能直接复制执行的命令。**

Windows 桌面版，单文件绿色程序，不安装、不联网、不写注册表。745 条命令与工具、6003 条可直接执行的用法，全部中文说明。

## English

**CMDBox** (Chinese name: 命令盒子) is a portable, single-file Windows app for looking up and copying common commands.

Instead of memorizing flags, pick **OS → purpose → command** and copy a ready-to-run example. It ships **745 entries** and **6,003 copy-ready usages** covering Debian, Ubuntu, Kali, Docker, CMD and PowerShell — each with a plain-language purpose, the syntax, and 6–20 real command lines you can paste straight into a terminal.

- No install, no network, no registry writes — one `.exe`, runs from a USB stick
- Fully usable with keyboard only (`←→` switch categories, `↑↓` change level, `Enter` copy, `F1` about)
- Fuzzy search: describe what you want in Chinese and it finds the command
- Command library is plain TSV (`src/data.txt`), add your own entries and rebuild with the C# compiler built into Windows

The interface text is Chinese; the commands and syntax are universal. Requires Windows 7 SP1 / 8.1 / 10 / 11 (32 or 64-bit) and .NET Framework 4.8 — grab `CMDBox.exe` from [Releases](../../releases/latest).

![Main window](screenshots/ui-main.png)

## 它解决什么问题

运维、渗透、开发经常遇到这种情况：知道要干什么，想不起用哪个命令、参数怎么写。翻 man 太慢，搜网页又常常是过时的片段。

CMDBox 把命令按「系统 → 用途 → 命令」三层归好，每条命令给出：

- **用途**：一句大白话说清它是干什么的
- **语法**：参数结构
- **常用命令**：6～20 条真实可用的写法，每条下面还有一行中文说明，点一下复制，粘到终端就能跑

## 覆盖范围

| 一级分类 | 说明 | 条数 |
| --- | --- | --- |
| 全部 | 不筛选 | 745 |
| Debian | 含通用命令 | 274 |
| Ubuntu | 含通用命令 | 259 |
| Kali | 系统命令 + 202 个渗透工具 | 450 |
| Docker | Docker 命令 + Docker Compose | 40 |
| Windows | CMD + PowerShell + 系统工具 | 172 |

专项条目也做了：网络排错一条龙、存储与磁盘（smartctl / badblocks / LVM / mdadm / nvme）、权限被拒排查、服务起不来排查、MAC 地址操作、wpa_cli 等。

![Three-level category menu](screenshots/ui-three-level.png)

## 下载

到 [Releases](../../releases/latest) 下载 `CMDBox.exe`，双击即可，无需安装。

**运行环境**：Windows 7 SP1 / 8.1 / 10 / 11，32 位与 64 位均可。需要 .NET Framework 4.8（Win10 1903 及以后、Win11 已自带；Win7 需先装）。

## 怎么用

- 三层分类：一级选系统，二级选用途，三级再细分（Kali 分「系统命令 / 软件工具」，Windows 分「CMD / PowerShell / 系统工具」）
- 搜索框说人话就行：`看端口被谁占用`、`怎么查坏道`、`抓包`、`提权`
- 全键盘可用：`←→` 选分类（自动展开下一级），`↑↓` 换层级，`Enter` 复制，`F1` 关于
- 每条用法右侧都有独立「复制」按钮，只复制命令，不带说明文字

![Command detail and copy button](screenshots/ui-keyboard-debian.png)

## 自己编译

不需要 Visual Studio，也不需要 .NET SDK，系统自带的 C# 编译器就够：

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 ^
  /out:CMDBox.exe /win32icon:src\app.ico /win32manifest:src\app.manifest ^
  /resource:src\data.txt,data.txt /resource:src\about_logo.png,about_logo.png ^
  /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll ^
  src\AssemblyInfo.cs src\Program.cs src\AboutForm.cs src\MainForm.cs
```

编译前先退出正在运行的 CMDBox.exe，否则会报文件占用。

## 项目结构

```
src/
  Program.cs        数据加载、搜索排序、自绘控件（列表、标签栏、详情页）
  MainForm.cs       主窗口布局、分类联动、快捷键、自检
  AboutForm.cs      关于窗口
  AssemblyInfo.cs   版本与作者信息
  app.manifest      DPI 与系统兼容声明
  app.ico           程序图标
  about_logo.png    关于页头像（内嵌）
  data.txt          命令库，Tab 分隔 8 列（系统/分类/名称/简介/语法/示例/关键词/说明）
USAGE.md            给使用者的完整说明
ANTIVIRUS-NOTICE.md 杀软误报的原因与处理办法
screenshots/        界面截图
```

`data.txt` 的格式：

```
系统 <TAB> 分类 <TAB> 名称 <TAB> 简介 <TAB> 语法 <TAB> 示例 <TAB> 关键词 <TAB> 说明
```

示例列里每条写成 `命令 || 一句话说明`，多条用 ` ;;; ` 分隔。

想加自己的命令，按这个格式加一行，重新编译即可。

## 常见问题

**杀毒软件报毒？**

单个自编译的 C# 程序没有数字签名，很容易被启发式引擎误判（尤其卡巴、火绒、Defender）。代码全程开源，可自行编译核对。详见 [ANTIVIRUS-NOTICE.md](ANTIVIRUS-NOTICE.md)。

**Win7 能用吗？**

可以，需要系统已装 SP1 与 .NET Framework 4.8。

**Linux 上能用吗？**

图形版不能（WinForms）。同一份命令库的终端版（bash 实现）正在做，之后会放到 `linux/` 目录。

## 版权

© 2026 Camellia，基于 MIT 协议开源，详见 [LICENSE](LICENSE)。

仓库：<https://github.com/Camellia-2/CmdBox>
