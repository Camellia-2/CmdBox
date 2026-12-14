<p align="center">
  <img src="banner.png" alt="CMDBox & CMDBox Collect" width="820">
</p>

<h1 align="center">CMD Box · 命令盒子 & CMD Box_Collect · 命令盒子集</h1>

<p align="center">
  <b>中文</b> &nbsp;·&nbsp; <b><a href="README-EN.md">English</a></b>
</p>

<p align="center">
  两个可以随时使用的 命令速查和备忘 小工具，适合网络运维和各种命令的学习使用者，单文件绿色版，不安装、不联网、不写注册表。
  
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
| 体积 | 约 576 KB（589,824 字节） | 约 219 KB（224,256 字节） |
| 下载 | `CMDBox.exe` | `CMDBoxCollect.exe` |

不想折腾、立刻要查命令 → 用 **`CMD Box`**；有自己的命令习惯、想攒一套私人库 → 用 **`CMD Box_Collect`**，都在 [Releases](https://github.com/Camellia-2/CmdBox/releases/latest) 里下载。

**继续看** [CMD Box 说明](#cmd-box--说明) 或 [CMD Box_Collect 说明](#cmd-box_collect--说明)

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

### 界面展示

**主界面**：左边三层分类，右边命令详情，每条用法右侧都有独立的「复制」按钮

<p align="center"><img src="CMDBox/Screenshot/界面-全部命令.png" width="860"></p>

**三层分类菜单**：一级选系统，二级选用途，三级最细

<p align="center"><img src="CMDBox/Screenshot/界面-三级菜单-行底色.png" width="860"></p>

**命令详情与一键复制**：每条命令有用途、语法、常用命令

<p align="center"><img src="CMDBox/Screenshot/界面-键盘选中Debian.png" width="860"></p>


### 下载与运行

到 [Releases](https://github.com/Camellia-2/CmdBox/releases/latest) 下载 `CMD Box.exe`，双击即用。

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

### 🚩 数据、备份与迁移  
> ⚠️`以下内容认真看`⚠️

- 首次运行`CMD Box_Collect.exe单文件`后，数据固定读写在`%APPDATA%\CMD Box_Collect\` 路径下
- `CMD Box_Collect.data.json` +`backup\` 同目录生成
- `CMD Box_Collect.data.json`（你的数据）和 `backup/`（自动备份文件夹）
- `CMD Box_Collect.exe单文件` 无论剪切到 D 盘、E 盘、还是 U 盘、任意目录，读的都是同一份`%APPDATA%` 数据
- `CMD Box_Collect.exe单文件` 旁边即使放了数据文件也不会被读取、不会被修改，程序也不会在旁边生成任何文件
- 只有`%APPDATA%` 本身不可写的极端情况，才会退回` .exe` 所在目录，保障正常运行（正常情况不会触发）
- 换电脑时 需要把`%APPDATA%`路径下的`CMD Box_Collect`整个文件夹拷贝到新电脑的`%APPDATA%`路径下使用
- 或用「导入导出」/自动备份迁移数据。
- Markdown 导出文件末尾有一行不可见的 `<!-- CMD Box_Collect-Data: ... -->` 注释，保留它才能无损导回
- 一键导出全部：可选 JSON 或 Markdown 作为整库备份
- JSON 备份建议使用 Chrome / Edge 直接拖入查看，或用 VS Code、Notepad++ 打开；

### 界面展示

**主界面**：左边自定义分类树，右边命令卡片与可复制的常用命令

<p align="center"><img src="CMD%20Box_Collect/Screenshot/main.png" width="860"></p>

**内置对照表**：Linux 目录结构与常用端口两页速查

<p align="center"><img src="CMD%20Box_Collect/Screenshot/reference.png" width="860"></p>

**IP / 端口检测**：解析域名、Ping 延迟、TCP 连通性

<p align="center"><img src="CMD%20Box_Collect/Screenshot/net-check.png" width="860"></p>


### 下载与运行

到 [Releases](https://github.com/Camellia-2/CmdBox/releases/latest) 下载 `CMD Box_Collect.exe`，双击即用。

**运行环境**：Windows 7 SP1 ~ Win 11 ；Win7 需要安装 `.NET Framework 4.8`（Win10 1903 之后、Win11 已自带）。

---

## 常见问题

**如 `CMD Box` 遭遇报毒**

纯属误报，仅 `CMD Box` 有小概率可能误报的情况，因为 `CMD Box` 记录了很多 Kali 的使用命令，又是单文件小体积无签名的可执行文件，很容易被误报，详情具体可参考 [关于可能会小概率报毒的说明](./CMDBox/ANTIVIRUS-NOTICE.md)

**需要联网吗？**

两个版本都不联网，所以也没有"检查更新"这类功能，后期有新功能会在此仓库更新。

**Windows 7 能用吗？**

可以，Windows 7 SP1 ~ Win 11 均可；Win7需要安装 **`.NET Framework 4.8`**（Win10 1903 之后、Win11 已自带）。

**能放 U 盘里带走吗？**

可以，两个都是单文件绿色版。`CMD Box_Collect` 记得把 `CMD Box_Collect.data.json` 一起拷走。

**Linux / macOS 能用吗？**

图形界面基于 WinForms，只能在 Windows 上运行，如有 macOS 等需求可以反馈。

---

## 版权

© 2026 Camellia，基于 MIT 协议开源，详见 [LICENSE](LICENSE)。

仓库：<https://github.com/Camellia-2/CmdBox>

<p align="right"><a href="README-EN.md">English →</a> · <a href="#中文">回到顶部 ↑</a></p>
