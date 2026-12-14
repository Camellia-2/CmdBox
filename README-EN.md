<p align="center">
  <img src="banner.png" alt="CMDBox & CMDBox Collect" width="820">
</p>

<h1 align="center">CMD Box & CMD Box_Command</h1>

<p align="center">
  <b><a href="README.md">中文</a></b> &nbsp;·&nbsp; <b>English</b>
</p>

<p align="center">
  Two handy tools—Command Quick Reference and Notes—that can be used at any time. They are suitable for network operations and maintenance professionals and for anyone learning various commands. Each is a single-file, standalone version: no installation required, no internet connection needed, and no registry modifications required.
</p>

---

<a id="english"></a>

# English

## How the two tools differ, and which to pick

**`CMD Box`** was written by the author early on for personal use. It ships with 745 built-in commands — if those happen to match your own habits, install it and start looking things up. **`CMDBox Collect`** was rebuilt from **`CMDBox`** just before release: it starts from empty, you define the categories yourself and collect commands according to your own OS and software habits, and it adds small refinements and upgrades on top of **CMD Box**. The two can be used side by side without interfering.

## At a glance: **`CMD Box & CMD Box_Collect`**

| | CMD Box | CMD Box_Collect |
| --- | --- | --- |
| In one word | Convenient — 745 entries ready to go | Flexible — keep only what you use |
| Where commands come from | Bundled, curated by the author | You build them, starting from empty |
| Editable | No — read-only lookup | Yes — add, edit, delete, drag categories, inline editing |
| Favorites | None | Yes, built-in "My Favorites" |
| UI language | Chinese | Chinese / English, switch anytime |
| Syntax highlighting | None | Shell / PowerShell / CMD / SQL / JSON / Python / Docker / K8s / Git and more |
| Import / export | None | JSON / CSV / TXT / Markdown, lossless round-trip |
| Auto backup | None | Snapshot before every write, last 30 kept |
| Extras | None | Built-in cheat sheets, IP / port connectivity check |
| Data location | All compiled into the exe | `CMDBoxCollect.data.json` + `backup/` next to the exe |
| Requirements | Win 7 SP1 ~ Win 11 | Win 7 SP1 ~ Win 11 |
| Size | ≈ 583 KB | ≈ 210 KB |
| Download | `CMDBox.exe` | `CMDBoxCollect.exe` |

Want zero tinkering and need a command right now → **`CMD Box`**. Have your own habits and want a private library → **`CMD Box_Collect`**. Both are on the [Releases](https://github.com/Camellia-2/CmdBox/releases/latest) page.

**Continue to** [CMD Box overview](#cmd-box--overview) or [CMD Box_Collect overview](#cmd-box_collect--overview)

---

## CMD Box — overview

### What it is

A command cheat sheet for the Windows desktop. In ops work, learning and development you often know *what* you want to do but not how to write the command: digging through notes is slow, and searching the web returns stale fragments. CMD Box organises **745 commands and tools, with 6,003 copy-ready usages**, into three levels — **OS → purpose → command**. Every entry has a plain-language purpose, the parameter syntax, and 6–20 real command lines you can actually run, one click to copy.

### Features

- **Three-level categories**: level one picks the OS (All / Debian / Ubuntu / Kali / Docker / Windows), level two the purpose, level three the specific topic (Kali splits into system commands / software tools; Windows splits into CMD / PowerShell / system utilities)
- **Fuzzy search**: just describe the goal in plain words. Search "who is holding this port" and you get lsof, ss, netstat; search "check for bad sectors" and you get smartctl, badblocks
- **Full keyboard control**: `←→` select a category and auto-expand the next level, `↑↓` change level, `Enter` copy, `PageUp / PageDown / Home / End` scroll the list, `F1` opens About
- **One-click copy**: every usage row has its own Copy button, which copies only the command, never the description
- **Single file**: the command library, icon and avatar are all compiled into the exe, so there are no side-car data files to carry along

### How to use

| I want to | Do this |
| --- | --- |
| Find a command | Type in the search box at the top, or click through the categories |
| Switch OS category | Click a tab at the top, or press `←` `→` |
| Change level | `↑` `↓` |
| Copy a usage line | `Enter`, or click Copy on the right of that row |
| Scroll quickly | `PageUp` / `PageDown`; jump to top or bottom with `Home` / `End` |
| Clear the search | `Esc` |
| See author and version | `F1` |

### Coverage

| Category | Contents | Entries |
| --- | --- | --- |
| All | No filter | 745 |
| Debian | Includes general commands | 274 |
| Ubuntu | Includes general commands | 259 |
| Kali | System commands + 202 penetration testing tools | 450 |
| Docker | Docker commands + Compose | 40 |
| Windows | CMD + PowerShell + system utilities | 172 |

There are also dedicated walk-through sets: a full network troubleshooting chain (check → connect → disconnect → forget → repair → test), storage and disks (smartctl / badblocks / LVM / mdadm / nvme / fstrim / hdparm), permission-denied triage, service-won't-start triage, MAC address handling, wpa_cli, and more.

### Screenshots

**Main window**: three-level categories on the left, command details on the right, a copy button on every usage line

<p align="center"><img src="CMDBox/Screenshot/界面-全部命令.png" width="860"></p>

**Three-level category menu**: OS → purpose → topic

<p align="center"><img src="CMDBox/Screenshot/界面-三级菜单-行底色.png" width="860"></p>

**Command detail with one-click copy**: purpose, syntax and ready-to-run usages

<p align="center"><img src="CMDBox/Screenshot/界面-键盘选中Debian.png" width="860"></p>


### Download and run

Get `CMDBox.exe` from [Releases](https://github.com/Camellia-2/CmdBox/releases/latest) and double-click it.

**Requirements**: Windows 7 SP1 ~ Win 11. On Windows 7 you need to install .NET Framework 4.8 first (included from Windows 10 1903 onward and in Windows 11).

---

## CMD Box_Collect — overview

### What it is

A fully local, freely organised, editable collection of your own commands. Single-file, small, easy to carry. Build categories level by level according to your own OS and software habits, and collect commands one at a time until you have a library that is yours alone. All data stays on your machine — no network, no upload, no account.

### Features

- **Multi-level custom categories**: as many levels as you like; drag category chips or list rows to reorder and to move items across levels
- **Command cards**: each entry holds name, purpose, syntax template, ready-to-copy usages, keywords and notes
- **Bilingual**: switch UI and content between Chinese and English at any time
- **My Favorites**: star frequently used commands; a built-in "My Favorites" category always exists
- **Syntax highlighting**: automatically colours Shell / PowerShell / CMD / SQL / HTML / JSON / Python / Node.js / Docker / Kubernetes / Git and more
- **Inline editing in the detail view**: add or remove individual usage lines directly, without opening a dialog
- **Built-in cheat sheets**: Linux directory structure and common ports, two pages with icons and fuzzy search
- **IP / port check**: type `IP` or `IP:port` and press Enter to resolve the hostname, measure ping latency and test TCP connectivity, with a one-click jump to ping.pe for multi-node checks
- **Import / export**: JSON / CSV / TXT / Markdown; exported Markdown reads directly in Obsidian, Typora, VS Code or GitHub, and imports back as-is
- **Auto backup**: a snapshot before every write, the latest 30 kept, restorable in-app
- **Adaptive window**: re-lays out as you resize, and remembers the size it had when you closed it

### How to use

| I want to | Do this |
| --- | --- |
| Search commands | Search box at the top; space-separated terms work (e.g. "port listen") |
| Select a command | Click the row, or press `↑` `↓` |
| Copy a usage line | Copy on the right of the "Usages" row in the detail view |
| Create a command | "＋ New command" at the top right |
| Manage categories | "Categories" at the top right |
| Import / export / backup | "Import & Export" at the top right |
| Look up directories or ports | "Cheat sheets" at the top right |
| Switch language | "EN / 中" at the top right |
| Test IP / port | Input box at the top right, press Enter |
| See author and version | `F1` |

**How to write usages**: when editing a command, put one usage per line in the form `command => description` (spaces required on both sides of `=>`), for example:

```text
systemctl restart nginx => restart the Nginx service
```

### Data, backup and migration

- On first run it creates `CMDBoxCollect.data.json` (your data) and `backup/` (auto backups) next to the exe
- If that folder is not writable (e.g. `C:\Program Files`), data automatically goes to `%APPDATA%\CMDBoxCollect\`
- Moving to another machine: copy the exe together with `CMDBoxCollect.data.json`, or take the data with you using Import & Export
- An exported Markdown file ends with an invisible `<!-- CMDBoxCollect-Data: ... -->` comment; keep it and the file imports back losslessly

### Screenshots

**Main window**: your own category tree on the left, command cards with copy-ready usages on the right

<p align="center"><img src="CMD%20Box_Collect/Screenshot/main.png" width="860"></p>

**Built-in cheat sheet**: Linux directory structure and common ports

<p align="center"><img src="CMD%20Box_Collect/Screenshot/reference.png" width="860"></p>

**IP / port check**: DNS resolution, ping latency and TCP connectivity

<p align="center"><img src="CMD%20Box_Collect/Screenshot/net-check.png" width="860"></p>


### Download and run

Get `CMDBoxCollect.exe` from [Releases](https://github.com/Camellia-2/CmdBox/releases/latest) and double-click it.

**Requirements**: Windows 7 SP1 ~ Win 11. On Windows 7 you need to install `.NET Framework 4.8` first (included from Windows 10 1903 onward and in Windows 11).

---

## FAQ

**`CMD Box` gets flagged by antivirus**

It is a false positive. Only `CMD Box` has a small chance of being flagged, because it records a lot of Kali usage commands and is a small, single-file, unsigned executable — exactly the shape heuristic engines distrust. For details see [the note on possible false positives](./CMDBox/ANTIVIRUS-NOTICE.md).

**Does it need internet access?**

Neither version connects to the network, so there is no "check for updates" feature either. New features will be published in this repository.

**Does it run on Windows 7?**

Yes — Windows 7 SP1 ~ Win 11. On Windows 7 you need to install **`.NET Framework 4.8`** (included from Windows 10 1903 onward and in Windows 11).

**Can I carry it on a USB stick?**

Yes, both are single-file portable builds. For `CMD Box_Collect`, remember to copy `CMDBoxCollect.data.json` along with it.

**Does it run on Linux / macOS?**

The GUI is built on WinForms, so Windows only. If you need macOS support, let me know.

---

## License

© 2026 Camellia, released under the MIT License — see [LICENSE](LICENSE).

Repository: <https://github.com/Camellia-2/CmdBox>

<p align="right"><a href="README.md">中文 →</a> · <a href="#english">Back to top ↑</a></p>
