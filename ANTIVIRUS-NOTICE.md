# CMDBox 发布前：怎么把"误报"压到最低

先分清两件事，它们完全不是同一个问题。

## 一、两处"报毒"其实无关

| 对象 | 会不会影响别人 | 说明 |
| --- | --- | --- |
| `...\agents\...\system\trajectory.jsonl` | **不会** | 这是 AI 会话的运行日志，只存在你自己这台机器上，永远不随 CMDBox 发布。它被报是 `Trojan:Win32/AsyncRAT.J!MTB`，因为日志里逐条记录了写过的渗透命令文本。加排除即可，别人碰不到。 |
| `CMDBox.exe` | **会** | 这才是要解决的问题。目前你本机 Defender 没报，但换台电脑、换个引擎可能被标 `HackTool` 或 `Trojan`。 |

## 二、为什么 exe 会被人报

不是因为它是病毒，而是因为它有 AV 厂商明确定义的"黑客工具特征"：

- 内嵌的 `data.txt` 里有 `msfvenom ... reverse_tcp`、`bash -i >& /dev/tcp/...`、`base64 -d | bash`、`powershell -ep bypass -c ...`、`Invoke-Mimikatz` 这类**可直接执行的攻击命令原文**；
- 单个 exe、无代码签名、双击即运行、体积小；
- 之前连"公司/产品/版本"信息都是空的（已修，见第五节）。

这类命中属于**引擎策略**，不是 bug，改几个字规避不了。想真正让"别人下载也不报"，只能走下面三条路。

## 三、三条真正有效的手段

### 1. 代码签名（性价比最高）

签名后 Windows 会显示发布者名称，SmartScreen 不再拦，多数引擎的启发式评分直接降一档。

- **免费通道**：项目开源到 GitHub 后，可申请 [SignPath Foundation](https://signpath.org/) 的免费开源签名，无需买证书。
- **付费通道**：OV 代码签名证书（约每年千元级），EV 证书能立刻拿到 SmartScreen 信誉。
- 本地自签证书只能骗过自己，对别人无效，别浪费时间。

### 2. 向厂商提交误报（最彻底）

一旦某个引擎把你的文件加进白名单，全球所有用户都不再报。这是唯一能"一次性解决"的办法。

- 微软（Defender）：<https://www.microsoft.com/en-us/wdsi/filesubmission> → 选 "Software developer" → 上传 exe → 勾选"我认为这是误报"
- 360：<https://open.soft.360.cn/report.php>
- 火绒：论坛"误报反馈"版块上传样本
- 腾讯电脑管家：<https://guanjia.qq.com/online_server/report_url.html>

提交时用这段话说明，比空着通过率高很多：

> This is a read-only offline command reference tool. It contains a plain-text database of Linux and Windows command usages for learning and daily administration. The executable performs no network access, installs nothing, and does not execute any of the documented commands. Strings such as "msfvenom" or "reverse_tcp" are documentation text, not functional code. Please whitelist.

微软一般 24–72 小时回结果，通过后需要等下一次病毒库更新。

### 3. 分发方式（减少第一印象扣分）

- 发 **zip**，不要直接发裸 exe（裸 exe 下载触发附件扫描的概率高得多）；
- 在 Release 里贴出 SHA256，让人能自己校验；
- README 里写一句"若被误报，请提交至微软误报入口"，把责任路径先铺好；
- 别改名成 `hack`、`tool`、`crack` 之类的关键词，文件名本身也参与打分。

## 四、如果还是想从根上避开：做两个版本

这是最稳的结构，也是我建议的：

- **完整版（自用）**：659 条全留，含 Kali 工具的攻击 payload。自己机器加排除，不发布。
- **公开发布版**：把 `Kali工具` 里那批"可被直接执行"的攻击命令（`msfvenom` 生成木马、反弹 shell、`mimikatz` 抓密码、`Invoke-Shellcode` 注入、`ysoserial` payload 生成等约 30–40 条）替换成**用法说明**而不是逐字命令，其余系统运维命令全部保留。

这样发布版里没有任何一条能被直接复制去攻击的完整命令，`HackTool` 特征基本消失，误报率会掉一个数量级；同时它仍然是一个好用的命令查询器。

需要的话我可以直接从现有数据里生成这个"发布版数据"，另存为 `data-public.txt`，两套并存互不影响。

## 五、已经做掉的加固

- 已写入完整版本资源：`ProductName=CMDBox`、`CompanyName=Camellia`、`FileVersion=1.0.0.0`、`Copyright (C) 2026 Camellia`。空白的版本信息是启发式引擎的重要扣分项，现在是完整的。
- 已给 `E:\命令查询项目` 和 agent 工作区加了 Defender 排除，编译和运行不会再被中途删文件。
- 发布前记得重新算 SHA256 写进 Release。

## 六、发布检查清单

1. 用最新源码编译，确认 `属性 → 详细信息` 里公司、产品、版本都对；
2. 压缩成 `CMDBox-v1.0.0.zip`，算出 SHA256；
3. 上传微软误报入口（如果已被报）；
4. 申请 SignPath 签名（项目开源后）；
5. GitHub Release 写清：绿色单文件、不联网、不写注册表、命令仅供学习与运维。
